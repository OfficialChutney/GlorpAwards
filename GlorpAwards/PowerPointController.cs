using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;
using Office = Microsoft.Office;

namespace GlorpAwards
{
    public class PowerPointController
    {
        private readonly string _filePath;
        private readonly int[] _indicesToReact;
        private PowerPoint.Application _app;
        private PowerPoint.Presentation _presentation;
        private PowerPoint.SlideShowWindow _ssw;

        public PowerPointController(string filePath, int[] indicesToReact)
        {
            _filePath = filePath;
            _indicesToReact = indicesToReact;
        }

        public void StartShow(string path)
        {
            /*_app = new PowerPoint.Application();
            _app.Visible = Office.MsoTriState.msoTrue;

            _presentation = _app.Presentations.Open(
                path,
                WithWindow: Office.MsoTriState.msoTrue
            );

            var settings = _presentation.SlideShowSettings;

            // Manual advance, no timings
            settings.AdvanceMode = PowerPoint.PpSlideShowAdvanceMode.ppSlideShowManualAdvance;

            // Optional: kiosk mode reduces what user can do from keyboard/mouse
            settings.ShowType = PowerPoint.PpSlideShowType.ppShowTypeKiosk;

            settings.Run();

            _ssw = _app.SlideShowWindows[1];*/
        }










    }
}
