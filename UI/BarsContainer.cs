using Terraria.UI;

namespace PlayerBars.UI {
    internal class BarsContainer : UIState {
        public HealthBar HealthBar;
        public ManaBar ManaBar;

        public static float Scale { set; get; } = 1.2f;

        private static int offset;
        public static int Offset
        {
            set { offset = value; }
            get
            {
                if (BarsOnTop) return -(offset+46);
                return offset;
            }
        }

        public static bool AutoHideOnFull { get; set; } = false;
        public static bool ShowHealthBar { get; set; } = true;
        public static bool ShowManaBar { get; set; } = true;
        public static bool BarsOnTop { get; set; } = false;

        public override void OnInitialize() {
            HealthBar = new HealthBar();
            ManaBar = new ManaBar();
            Offset = 28;

            Append(HealthBar);
            Append(ManaBar);
        }
    }
}
