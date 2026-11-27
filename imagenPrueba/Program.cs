using Heirloom.Desktop;
using Heirloom;

namespace Tutorial
{
    internal class Program
    {
        private static Image _barca;
        private static Vector posicio;
        private static void Main(string[] args)
        {
            Application.Run(() =>
            {
                // Create a window
                var window = new Window("Konnichiwa Sekai", (600, 800));

                _barca  = new Image("img/llanxa0.png");
                posicio = new Vector(0,0);

                // Creates an update loop, this OnUpdate each iteration.
                var loop = GameLoop.Create(window.Graphics, OnUpdate, 60);
                loop.Start(); // Go!
            });
        }
        private static void OnUpdate(GraphicsContext gfx, float dt)
        {
            gfx.Clear(Color.Violet);

            gfx.DrawImage(_barca, posicio);


        }
    }
}