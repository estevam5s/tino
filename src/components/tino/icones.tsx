import { Box, Braces, ChartColumn, FileText, Globe, Hammer, Languages, Microscope, Presentation, Table2, type LucideProps } from "lucide-react";
const I = { cubo: Box, slides: Presentation, lupa: Microscope, martelo: Hammer, documento: FileText, planilha: Table2, grafico: ChartColumn, lingua: Languages, aft: Braces } as Record<string, typeof Box>;
export const IconeF = ({ n, ...p }: { n: string } & LucideProps) => { const X = I[n] ?? Globe; return <X {...p} />; };
