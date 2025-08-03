import ThemeControllerButton from "../btns/theme-controller-btn";



export default function DefaultMenu() {
  return (
    <div className="navbar bg-primary text-primary-content">
        <button className="btn btn-ghost text-xl">FocaAi</button>
        
        <div className="flex-1">
            <ul className="menu menu-horizontal px-1">
                <li><a href="/">Home</a></li>
                <li><a href="/cadastrar">Cadastrar</a></li>
                <li><a href="/sobre">Sobre</a></li>
            </ul>        
        </div>
        <ThemeControllerButton />
    </div>
  );
}
