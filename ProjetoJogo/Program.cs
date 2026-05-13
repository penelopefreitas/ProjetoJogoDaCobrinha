namespace ProjetoJogo
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        /// [STAThread] -> é necessário para componentes gráficos para o Windows Forms funcionarem corretamente.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles(); //<- Ativa o visual moderno do windows. Sem isso, os botões e componentes ficam com aparêncoa antiga.

            //Configuração para comptibilidade de renderização(renderizar -> mostrar na tela) de texto.
            // false -> usa o mecanismo mais moderno.
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form1()); //<- Inicia a aplicação. Abre a janela Form1 | Enquanto o form estiver aberto o programa continuará executando.
        }
    }
}