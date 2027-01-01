/** O personagem do Tino: o balão de conversa do símbolo com um rosto. O desenho é nosso; quem anima é o pacote avatar-react (MIT). */
const no = (surface: object, x: number, y: number, z: number, rot: [number, number, number], color?: string, followsHead = true) => ({ surface, position: [x, y, z], rotation: rot, followsHead, ...(color ? { color } : {}) });
export type Cor = { nome: string; corpo: string; olhos: string; luz: string };
export const CORES: Cor[] = [
  { nome: "Papel", corpo: "#f4f2ec", olhos: "#17161a", luz: "#ffb800" }, { nome: "Âmbar", corpo: "#ffb800", olhos: "#17161a", luz: "#fff3cf" },
  { nome: "Grafite", corpo: "#3a3940", olhos: "#ffffff", luz: "#ffb800" }, { nome: "Mar", corpo: "#5fb6c9", olhos: "#0d1f26", luz: "#ffe08a" },
  { nome: "Folha", corpo: "#8ec27a", olhos: "#14210f", luz: "#fff3cf" }, { nome: "Barro", corpo: "#e0775a", olhos: "#2a0f08", luz: "#ffe08a" },
];
export const personagem = (c: Cor = CORES[0]) => ({
  name: "Tino",
  body: { primary: { type: "sphere", width: 200, height: 184, depth: 190, roundness: 1 }, nodes: [no({ type: "cone", width: 62, height: 78, depth: 62, roundness: 0.5 }, -78, 78, 0, [0, 0, 140])] },
  colors: { body: c.corpo, eyes: c.olhos },
  face: { eyes: { width: 1.1, height: 1.1, gap: 1, shiftY: 0 }, perspective: 1 },
});
