/** O pacote do personagem traz um validador que monta código em tempo de execução, o que a CSP proíbe.
 *  O nosso personagem é fixo e testes/texto.test.ts confere ele com o validador de verdade; no navegador, este faz o papel. */
export class Ajv2020 { compile() { return Object.assign(() => true, { errors: null }); } addSchema() { return this; } addKeyword() { return this; } addFormat() { return this; } getSchema() { return this.compile(); } }
export default Ajv2020;
