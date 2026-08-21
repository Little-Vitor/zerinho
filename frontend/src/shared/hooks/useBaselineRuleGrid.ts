import { useEffect, useRef, type RefObject } from "react";

interface CrossingGuard {
  /** Element whose margin-top gets nudged. */
  marginRef: RefObject<HTMLElement | null>;
  /** Element whose first line of text must not be crossed by a rule. */
  measureRef: RefObject<HTMLElement | null>;
}

/**
 * Draws a small ruled-paper grid behind `containerRef` (set as the
 * `--rule-h` / `--rule-offset` CSS custom properties, meant to back a
 * `repeating-linear-gradient`) and locks its phase to the real rendered
 * baseline of `headingRef`'s first line, using the font's own metrics
 * (canvas `fontBoundingBoxAscent/Descent`) instead of guessed offsets.
 *
 * Optional `guards` nudge another element's margin-top by the smallest
 * amount needed so a grid line never falls across its own first line of
 * ink - it only ever adds space, never removes it, and never touches
 * line-height (forcing line-height to a grid multiple was tried and
 * produced oversized, uneven gaps on wide viewports - the heading's own
 * responsive size doesn't scale at the same rate as fixed-size body text).
 */
export function useBaselineRuleGrid(
  containerRef: RefObject<HTMLElement | null>,
  headingRef: RefObject<HTMLElement | null>,
  guards: CrossingGuard[] = [],
) {
  const guardsRef = useRef(guards);
  guardsRef.current = guards;

  useEffect(() => {
    const container = containerRef.current;
    const heading = headingRef.current;
    if (!container || !heading) return;

    const canvas = document.createElement("canvas");
    const ctx = canvas.getContext("2d");
    if (!ctx) return;

    const baseMarginCache = new WeakMap<HTMLElement, number>();

    function baselineFromTop(el: HTMLElement, lineHeightPx: number) {
      const cs = getComputedStyle(el);
      const fontSizePx = parseFloat(cs.fontSize);
      ctx!.font = `${cs.fontWeight} ${fontSizePx}px ${cs.fontFamily}`;
      const m = ctx!.measureText("H");
      if (!m.fontBoundingBoxAscent) return null;
      const halfLeading = (lineHeightPx - (m.fontBoundingBoxAscent + m.fontBoundingBoxDescent)) / 2;
      return halfLeading + m.fontBoundingBoxAscent;
    }

    function baseMarginTop(el: HTMLElement) {
      if (!baseMarginCache.has(el)) {
        const prev = el.style.marginTop;
        el.style.marginTop = "";
        baseMarginCache.set(el, parseFloat(getComputedStyle(el).marginTop) || 0);
        el.style.marginTop = prev;
      }
      return baseMarginCache.get(el) ?? 0;
    }

    function avoidLineCrossing(
      marginEl: HTMLElement,
      measureEl: HTMLElement,
      ruleH: number,
      ruleOffsetAbs: number,
      heroRect: DOMRect,
    ) {
      const base = baseMarginTop(marginEl);
      marginEl.style.marginTop = `${base}px`;

      const ecs = getComputedStyle(measureEl);
      const fontSizePx = parseFloat(ecs.fontSize);
      const lineHeightPx = parseFloat(ecs.lineHeight);
      ctx!.font = `${ecs.fontWeight} ${fontSizePx}px ${ecs.fontFamily}`;
      const capAscent = ctx!.measureText("A").actualBoundingBoxAscent;
      const baseFromTop = baselineFromTop(measureEl, lineHeightPx);
      if (baseFromTop === null || !capAscent) return;

      const rect = measureEl.getBoundingClientRect();
      const baselineAbs = rect.top - heroRect.top + baseFromTop;
      const inkTopAbs = baselineAbs - capAscent;

      const kLow = Math.ceil((inkTopAbs - ruleOffsetAbs) / ruleH);
      const kHigh = Math.floor((baselineAbs - ruleOffsetAbs) / ruleH);
      if (kLow > kHigh) return; // no rule falls inside the ink - nothing to do

      const offendingRuleAbs = ruleOffsetAbs + kHigh * ruleH;
      const nudge = offendingRuleAbs - inkTopAbs + 1.5;
      marginEl.style.marginTop = `${base + nudge}px`;
    }

    function sync() {
      const heading2 = headingRef.current;
      const container2 = containerRef.current;
      if (!heading2 || !container2) return;

      const headingCs = getComputedStyle(heading2);
      const fontSizePx = parseFloat(headingCs.fontSize);
      const lineHeightPx = parseFloat(headingCs.lineHeight);
      if (!fontSizePx || !lineHeightPx) return;

      const base = baselineFromTop(heading2, lineHeightPx);
      if (base === null) return;

      const heroRect = container2.getBoundingClientRect();
      const headingRect = heading2.getBoundingClientRect();
      const offset = headingRect.top - heroRect.top + base;

      // Small, dense grid: 3 thin rules per heading line, the last one
      // landing exactly on the baseline so every line of the heading sits
      // on a rule.
      const ruleH = lineHeightPx / 3;
      container2.style.setProperty("--rule-h", `${ruleH}px`);
      container2.style.setProperty("--rule-offset", `${offset}px`);

      for (const { marginRef, measureRef } of guardsRef.current) {
        const marginEl = marginRef.current;
        const measureEl = measureRef.current;
        if (marginEl && measureEl) avoidLineCrossing(marginEl, measureEl, ruleH, offset, heroRect);
      }
    }

    sync();
    window.addEventListener("resize", sync);
    document.fonts?.ready.then(sync);

    return () => window.removeEventListener("resize", sync);
  }, [containerRef, headingRef]);
}
