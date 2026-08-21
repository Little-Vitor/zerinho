const KNOWN_DOMAINS = [
  "gmail.com",
  "outlook.com",
  "hotmail.com",
  "yahoo.com",
  "yahoo.com.br",
  "icloud.com",
  "live.com",
  "uol.com.br",
  "bol.com.br",
  "terra.com.br",
  "globo.com",
  "msn.com",
];

function levenshteinDistance(a: string, b: string): number {
  const rows = a.length + 1;
  const cols = b.length + 1;
  const matrix: number[][] = Array.from({ length: rows }, () => new Array<number>(cols).fill(0));

  for (let i = 0; i < rows; i++) matrix[i][0] = i;
  for (let j = 0; j < cols; j++) matrix[0][j] = j;

  for (let i = 1; i < rows; i++) {
    for (let j = 1; j < cols; j++) {
      const cost = a[i - 1] === b[j - 1] ? 0 : 1;
      matrix[i][j] = Math.min(matrix[i - 1][j] + 1, matrix[i][j - 1] + 1, matrix[i - 1][j - 1] + cost);
    }
  }

  return matrix[rows - 1][cols - 1];
}

/**
 * Sugere a correção de um domínio de e-mail comum digitado com erro de digitação
 * (ex.: "@gmai.com" -> "@gmail.com"). Retorna null se o e-mail não tiver "@", se o
 * domínio já for válido/desconhecido, ou se a distância for grande demais para ser
 * um erro de digitação plausível (evita sugerir para domínios corporativos legítimos).
 */
export function suggestEmailCorrection(email: string): string | null {
  const trimmed = email.trim();
  const atIndex = trimmed.lastIndexOf("@");
  if (atIndex === -1 || atIndex === trimmed.length - 1) {
    return null;
  }

  const localPart = trimmed.slice(0, atIndex);
  const domain = trimmed.slice(atIndex + 1).toLowerCase();

  if (KNOWN_DOMAINS.includes(domain)) {
    return null;
  }

  let closest: string | null = null;
  let closestDistance = Infinity;

  for (const known of KNOWN_DOMAINS) {
    const distance = levenshteinDistance(domain, known);
    if (distance < closestDistance) {
      closestDistance = distance;
      closest = known;
    }
  }

  const maxDistanceAllowed = closest && closest.length > 6 ? 2 : 1;
  if (!closest || closestDistance === 0 || closestDistance > maxDistanceAllowed) {
    return null;
  }

  return `${localPart}@${closest}`;
}
