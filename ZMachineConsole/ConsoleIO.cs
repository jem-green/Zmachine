using System;
using System.IO;
using ZMachineLibrary;

namespace ZMachineConsole
{
    public class ConsoleIO : IZmachineIO
    {
        #region Event handling

        /// <summary>
        /// Occurs when the Zmachine recives a message.
        /// </summary>
        public event EventHandler<TextEventArgs> TextReceived;

        /// <summary>
        /// Handles the actual event
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnTextReceived(TextEventArgs e)
        {
            EventHandler<TextEventArgs> handler = TextReceived;
            if (handler != null)
                handler(this, e);
        }

        #endregion
        #region Fields

        private int consoleWidth = 75;
        private int zoneWidth = 15;
        private int compactWidth = 3;
        private int hpos = 0;
        private int vpos = 0;
        private string input = "";
        private string output = "";
        protected readonly object lockObject = new Object();
        private int _lines;
		private readonly ConsoleColor _defaultFore;
		private readonly ConsoleColor _defaultBack;
		private int _window;
		private readonly bool _redirected;

        #endregion
        #region Constructors
        public ConsoleIO()
		{
			_redirected = Console.IsInputRedirected || Console.IsOutputRedirected;
			if (_redirected)
			{
				_defaultFore = ConsoleColor.Gray;
				_defaultBack = ConsoleColor.Black;
				return;
			}

			Console.SetBufferSize(Console.WindowWidth, Console.WindowHeight);
			Console.SetCursorPosition(0, Console.WindowHeight-1);
			_defaultFore = Console.ForegroundColor;
			_defaultBack = Console.BackgroundColor;
		}
		#endregion
		#region Properties
		public int Compact
		{
			get
			{
				return (compactWidth);
			}
			set
			{
				compactWidth = value;
			}
		}

        public string Input
        {
            set
            {
                // need to wait here while the input is being read
                lock (lockObject)
                {
                    input = input + value;
                }
            }
        }

        public string Output
        {
            get
            {
                string temp;
                // need to wait here while the output is being written
                lock (lockObject)
                {
                    temp = output;
                    output = "";
                }
                return (temp);
            }
        }

        public int Hpos
        {
            get
            {
                return (hpos);
            }
        }

        public int Vpos
        {
            get
            {
                return (vpos);
            }
        }

		public int Width
		{
			get
			{
				return (consoleWidth);
			}
			set
			{
				consoleWidth = value;
			}
		}

		public int Window
		{
			get
			{
				return (_window);
			}
			set
			{
				_window = value;
			}
		}

		public int Zone
        {
            get
            {
                return (zoneWidth);
            }
            set
            {
                zoneWidth = value;
            }
        }


		#endregion
		#region Methods

		public void Clear()
		{
		}

		public Cursor Position(int window)
		{
			return (new Cursor(hpos,vpos));
		}

		public void Print(string s)
		{
			Console.Write(s);
		}

		public string Read(int max)
		{
			if (_redirected)
			{
				string redirectedInput = Console.ReadLine() ?? string.Empty;
				return redirectedInput.Substring(0, Math.Min(redirectedInput.Length, max));
			}

#if SIMPLE_IO
			string s = Console.ReadLine();
			Console.WriteLine(string.Empty);
			return s?.Substring(0, Math.Min(s.Length, max));
#else
			string s = string.Empty;
			ConsoleKeyInfo key = new ConsoleKeyInfo();

			do
			{
				if(Console.KeyAvailable)
				{
					key = Console.ReadKey(true);
					switch(key.Key)
					{
						case ConsoleKey.Backspace:
							if(s.Length > 0)
							{
								s = s.Remove(s.Length-1, 1);
								Console.Write(key.KeyChar);
							}
							break;
						case ConsoleKey.Enter:
							break;
						default:
							s += key.KeyChar;
							Console.Write(key.KeyChar);
							break;
					}
				}
			}
			while(key.Key != ConsoleKey.Enter);

			Console.WriteLine(string.Empty);
			return s;
#endif
		}

		public char ReadChar()
		{
			if (_redirected)
			{
				string line = Console.ReadLine() ?? string.Empty;
				return line.Length > 0 ? line[0] : '\n';
			}

			return Console.ReadKey(true).KeyChar;
		}

		public void SetCursor(ushort line, ushort column, ushort window)
		{
			if (_redirected)
				return;

			Console.SetCursorPosition(column-1, line-1);
		}

		public void SetWindow(ushort window)
		{
			if (_redirected)
				return;

            if (window == 0)
            {
                Console.SetCursorPosition(0, Console.WindowHeight - 1);
            }
		}

		public void EraseWindow(ushort window)
		{
			if (_redirected)
				return;

			ConsoleColor c = Console.BackgroundColor;
			Console.BackgroundColor = _defaultBack;
			Console.Clear();
			Console.BackgroundColor = c;
		}

		public void BufferMode(bool buffer)
		{
		}

		public void SplitWindow(ushort lines)
		{
			_lines = lines;
		}

		public void ShowStatus()
		{
		}

		public void SetTextStyle(TextStyle textStyle)
		{
			if (_redirected)
				return;

			switch(textStyle)
			{
				case TextStyle.Roman:
                    {
                        Console.ResetColor();
                        break;
                    }
				case TextStyle.Reverse:
                    {
                        ConsoleColor temp = Console.BackgroundColor;
                        Console.BackgroundColor = Console.ForegroundColor;
                        Console.ForegroundColor = temp;
                        break;
                    }
				case TextStyle.Bold:
                    {
                        break;
                    }
				case TextStyle.Italic:
                    {
                        break;
                    }
				case TextStyle.FixedPitch:
                    {
                        break;
                    }
				default:
                    {
                        throw new ArgumentOutOfRangeException(nameof(textStyle), textStyle, null);
                    }
			}
		}

		public void SetColor(ZColor foreground, ZColor background)
		{
			if (_redirected)
				return;

			Console.ForegroundColor = ZColorToConsoleColor(foreground, true);
			Console.BackgroundColor = ZColorToConsoleColor(background, false);
		}

		public void SoundEffect(ushort number)
		{
			if (_redirected)
				return;

            if (number == 1)
            {
                Console.Beep(2000, 300);
            }
            else if (number == 2)
            {
                Console.Beep(250, 300);
            }
		}

		public void Quit()
		{
		}

		public bool Save(Stream s)
		{
			FileStream fs = File.Create(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "save"));
			s.CopyTo(fs);
			fs.Close();
			return true;
		}

		public Stream Restore()
		{
			FileStream fs = File.OpenRead(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "save"));
			return fs;
		}

        #endregion
        #region Private

        private ConsoleColor ZColorToConsoleColor(ZColor c, bool fore)
		{
			switch(c)
			{
				case ZColor.PixelUnderCursor:
				case ZColor.Current:
					return fore ? Console.ForegroundColor : Console.BackgroundColor;
				case ZColor.Default:
					return fore ? _defaultFore : _defaultBack;
				case ZColor.Black:
					return ConsoleColor.Black;
				case ZColor.Red:
					return ConsoleColor.Red;
				case ZColor.Green:
					return ConsoleColor.Green;
				case ZColor.Yellow:
					return ConsoleColor.Yellow;
				case ZColor.Blue:
					return ConsoleColor.Blue;
				case ZColor.Magenta:
					return ConsoleColor.Magenta;
				case ZColor.Cyan:
					return ConsoleColor.Cyan;
				case ZColor.White:
					return ConsoleColor.White;
				case ZColor.DarkishGrey:
					return ConsoleColor.DarkGray;
				case ZColor.LightGrey:
					return ConsoleColor.Gray;
				case ZColor.MediumGrey:
					return ConsoleColor.Gray;
				case ZColor.DarkGrey:
					return ConsoleColor.DarkGray;
			}
			return Console.ForegroundColor;
		}

        #endregion
	}
}
