export interface Country {
  code: string;
  name: string;
  dialCode: string;
}

/** Lista de países com código de discagem, Brasil primeiro (caso mais comum). */
export const COUNTRIES: Country[] = [
  { code: "BR", name: "Brasil", dialCode: "55" },
  { code: "US", name: "Estados Unidos", dialCode: "1" },
  { code: "PT", name: "Portugal", dialCode: "351" },
  { code: "AR", name: "Argentina", dialCode: "54" },
  { code: "UY", name: "Uruguai", dialCode: "598" },
  { code: "PY", name: "Paraguai", dialCode: "595" },
  { code: "CL", name: "Chile", dialCode: "56" },
  { code: "BO", name: "Bolívia", dialCode: "591" },
  { code: "CO", name: "Colômbia", dialCode: "57" },
  { code: "PE", name: "Peru", dialCode: "51" },
  { code: "MX", name: "México", dialCode: "52" },
  { code: "CA", name: "Canadá", dialCode: "1" },
  { code: "ES", name: "Espanha", dialCode: "34" },
  { code: "FR", name: "França", dialCode: "33" },
  { code: "DE", name: "Alemanha", dialCode: "49" },
  { code: "IT", name: "Itália", dialCode: "39" },
  { code: "GB", name: "Reino Unido", dialCode: "44" },
  { code: "JP", name: "Japão", dialCode: "81" },
  { code: "CN", name: "China", dialCode: "86" },
  { code: "AU", name: "Austrália", dialCode: "61" },
];
