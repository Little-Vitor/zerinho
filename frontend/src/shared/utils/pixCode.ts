/**
 * Gera o payload "Pix Copia e Cola" (BR Code) estático, seguindo o padrão do
 * Banco Central (baseado em EMV QRCPS). Não depende de nenhuma API de banco —
 * é só uma string que qualquer app de banco lê como "chave + valor".
 */

function tlv(id: string, value: string): string {
  return `${id}${value.length.toString().padStart(2, "0")}${value}`;
}

/** Remove acentos e caracteres fora do padrão aceito pelos campos do BR Code. */
function sanitize(value: string, maxLength: number): string {
  const normalized = value
    .normalize("NFD")
    .replace(/[̀-ͯ]/g, "")
    .replace(/[^a-zA-Z0-9 ]/g, "")
    .toUpperCase()
    .trim();
  return normalized.slice(0, maxLength) || "NA";
}

function crc16(payload: string): string {
  let crc = 0xffff;
  for (let i = 0; i < payload.length; i++) {
    crc ^= payload.charCodeAt(i) << 8;
    for (let j = 0; j < 8; j++) {
      crc = (crc & 0x8000) !== 0 ? (crc << 1) ^ 0x1021 : crc << 1;
      crc &= 0xffff;
    }
  }
  return crc.toString(16).toUpperCase().padStart(4, "0");
}

export interface PixCodeInput {
  pixKey: string;
  receiverName: string;
  receiverCity?: string;
  amount: number;
  /** Identificador da transação (opcional, até 25 caracteres alfanuméricos). */
  txId?: string;
}

export function buildPixCode({ pixKey, receiverName, receiverCity, amount, txId }: PixCodeInput): string {
  const merchantAccountInfo = tlv("00", "br.gov.bcb.pix") + tlv("01", pixKey.trim());

  const additionalData = tlv("05", (txId && txId.slice(0, 25)) || "***");

  const fields =
    tlv("00", "01") +
    tlv("26", merchantAccountInfo) +
    tlv("52", "0000") +
    tlv("53", "986") +
    tlv("54", amount.toFixed(2)) +
    tlv("58", "BR") +
    tlv("59", sanitize(receiverName, 25)) +
    tlv("60", sanitize(receiverCity ?? "BRASIL", 15)) +
    tlv("62", additionalData);

  const payloadWithCrcTag = `${fields}6304`;
  return `${payloadWithCrcTag}${crc16(payloadWithCrcTag)}`;
}
