/**
 * Valida o FORMATO de uma chave Pix (CPF, CNPJ, e-mail, telefone ou chave aleatória),
 * incluindo o dígito verificador real de CPF/CNPJ.
 *
 * Isso NÃO confirma que a chave está de fato registrada/ativa no Pix de alguém —
 * essa consulta (DICT) só é acessível a instituições financeiras licenciadas pelo
 * Banco Central, não a aplicações de terceiros como este app.
 */

export type PixKeyType = "cpf" | "cnpj" | "email" | "phone" | "random";

function onlyDigits(value: string): string {
  return value.replace(/\D/g, "");
}

function isValidCPF(rawCpf: string): boolean {
  const cpf = onlyDigits(rawCpf);
  if (cpf.length !== 11 || /^(\d)\1{10}$/.test(cpf)) return false;

  const digits = cpf.split("").map(Number);

  const firstCheck = digits.slice(0, 9).reduce((sum, digit, i) => sum + digit * (10 - i), 0);
  const firstRemainder = firstCheck % 11;
  const firstExpected = firstRemainder < 2 ? 0 : 11 - firstRemainder;
  if (digits[9] !== firstExpected) return false;

  const secondCheck = digits.slice(0, 10).reduce((sum, digit, i) => sum + digit * (11 - i), 0);
  const secondRemainder = secondCheck % 11;
  const secondExpected = secondRemainder < 2 ? 0 : 11 - secondRemainder;
  return digits[10] === secondExpected;
}

function isValidCNPJ(rawCnpj: string): boolean {
  const cnpj = onlyDigits(rawCnpj);
  if (cnpj.length !== 14 || /^(\d)\1{13}$/.test(cnpj)) return false;

  const digits = cnpj.split("").map(Number);
  const firstWeights = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
  const secondWeights = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

  const firstCheck = digits.slice(0, 12).reduce((sum, digit, i) => sum + digit * firstWeights[i], 0);
  const firstRemainder = firstCheck % 11;
  const firstExpected = firstRemainder < 2 ? 0 : 11 - firstRemainder;
  if (digits[12] !== firstExpected) return false;

  const secondCheck = digits.slice(0, 13).reduce((sum, digit, i) => sum + digit * secondWeights[i], 0);
  const secondRemainder = secondCheck % 11;
  const secondExpected = secondRemainder < 2 ? 0 : 11 - secondRemainder;
  return digits[13] === secondExpected;
}

const EMAIL_REGEX = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
const RANDOM_KEY_REGEX = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

export interface PixKeyValidationResult {
  valid: boolean;
  type: PixKeyType | null;
}

export function validatePixKeyFormat(rawKey: string): PixKeyValidationResult {
  const key = rawKey.trim();
  if (!key) return { valid: false, type: null };

  if (EMAIL_REGEX.test(key)) return { valid: true, type: "email" };
  if (RANDOM_KEY_REGEX.test(key)) return { valid: true, type: "random" };

  const digitsOnly = onlyDigits(key);

  if (key.startsWith("+") && digitsOnly.length >= 12 && digitsOnly.length <= 13) {
    return { valid: true, type: "phone" };
  }

  if (digitsOnly.length === 11) {
    return { valid: isValidCPF(digitsOnly), type: "cpf" };
  }

  if (digitsOnly.length === 14) {
    return { valid: isValidCNPJ(digitsOnly), type: "cnpj" };
  }

  return { valid: false, type: null };
}
