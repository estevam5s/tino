/** Um olho atento dentro do balão de conversa. Arquivos em docs/marca. */
export const BALAO = "M128 20A108 108 0 1 1 128 236H32A12 12 0 0 1 20 224V128A108 108 0 0 1 128 20ZM150 60A46 46 0 1 0 150 152A46 46 0 1 0 150 60Z";
export const Olho = ({ className }: { className?: string }) => <svg viewBox="0 0 256 256" className={className} aria-hidden="true"><path fill="currentColor" fillRule="evenodd" d={BALAO} /><circle cx="150" cy="106" r="46" fill="#ffb800" /><circle className="olho-pupila" cx="162" cy="96" r="21" fill="#17161a" /></svg>;
export const Marca = Olho; export const Simbolo = Olho;
