using System.Collections.Generic;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;


namespace WordtoXmlconversion
{
   
    public class ShellWait : IDisposable
    {
        private int _waitingTime = 600 * 1000; // 10 min
        public int WaitingTime
        {
            get { return this._waitingTime; }
            set { this._waitingTime = value; }
        }

        public int WaitingMin
        {
            set { this._waitingTime = value * 60 * 1000; }
        }

        private Process _process;
        private bool _running = false;

        private bool _interactive;
        public bool InteractiveMode
        {
            get { return this._interactive; }
        }

        private bool _wait = true;

        private StringBuilder _error = null;
        public string Error
        {
            get { return this._error == null ? String.Empty : this._error.ToString(); }
        }

        private StringBuilder _output = null;
        public string Output
        {
            get { return this._output == null ? String.Empty : this._output.ToString(); }
        }

        public ShellWait(string application, string directory, bool wait)
        {
            this._process = new Process();

            if (wait)
            {
                this._process.StartInfo.UseShellExecute = false;
                this._process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                this._process.StartInfo.CreateNoWindow = true;

                this._process.StartInfo.RedirectStandardInput = true;
                this._process.StartInfo.RedirectStandardOutput = true;
                this._process.StartInfo.RedirectStandardError = true;

                this._process.StartInfo.StandardOutputEncoding = Encoding.UTF8;
                this._process.StartInfo.StandardErrorEncoding = Encoding.UTF8;
            }
            else
            {
                this._process.StartInfo.UseShellExecute = true;
                this._process.StartInfo.WindowStyle = ProcessWindowStyle.Minimized;
            }

            if (directory != null) this._process.StartInfo.WorkingDirectory = directory;

            this._process.StartInfo.FileName = application;

            this._process.OutputDataReceived += new DataReceivedEventHandler(process_OutputDataReceived);
            this._process.ErrorDataReceived += new DataReceivedEventHandler(process_ErrorDataReceived);
            this._process.Exited += new EventHandler(process_Exited);

            this._wait = wait;
            this._error = new StringBuilder();
            this._output = new StringBuilder();
        }

        public void Start(Dictionary<string, string> environmentVariables = null)
        {
            if (this._running == false)
            {
                this._running = true;
                this._interactive = true;

                this.SetEnvironmentVariables(environmentVariables);

                this._process.Start();

                if (this._wait)
                {
                    this._process.BeginOutputReadLine();
                    this._process.BeginErrorReadLine();

                    //this._process.PriorityClass = ProcessPriorityClass.High;
                    this._process.WaitForExit(this._waitingTime);
                }
            }
        }

        private void SetEnvironmentVariables(Dictionary<string, string> environmentVariables)
        {
            if (environmentVariables != null)
            {
                foreach (KeyValuePair<string, string> kvp in environmentVariables)
                {
                    string variable = Environment.GetEnvironmentVariable(kvp.Key);
                    if (string.IsNullOrEmpty(variable)) Environment.SetEnvironmentVariable(kvp.Key, kvp.Value, EnvironmentVariableTarget.Process);

                    //if (!this._process.StartInfo.EnvironmentVariables.ContainsKey(kvp.Key))
                    //{ this._process.StartInfo.EnvironmentVariables.Add(kvp.Key, kvp.Value); }
                }
            }
        }

        public void Start(string arguments, Dictionary<string, string> environmentVariables = null)
        {
            if (this._running == false)
            {
                this._running = true;
                this._interactive = false;

                this._process.StartInfo.Arguments = arguments;

                this.SetEnvironmentVariables(environmentVariables);

                this._process.Start();

                if (this._wait)
                {
                    this._process.BeginOutputReadLine();
                    this._process.BeginErrorReadLine();

                    //this._process.PriorityClass = ProcessPriorityClass.High;
                    this._process.WaitForExit(this._waitingTime);
                }
            }
        }

        public void Abort()
        {
            if (!this._process.HasExited) this._process.Kill();
        }

        public void SendInput(string input)
        {
            this._process.StandardInput.Write(input);
            this._process.StandardInput.Flush();
        }

        private void process_OutputDataReceived(object sendingProcess, DataReceivedEventArgs outLine)
        {
            if (outLine.Data != null)
            { this._output.AppendLine(outLine.Data); }
        }

        private void process_ErrorDataReceived(object sendingProcess, DataReceivedEventArgs outLine)
        {
            if (outLine.Data != null)
            { this._error.AppendLine(outLine.Data); }
        }

        private void process_Exited(object sender, EventArgs e)
        {
            _running = false;
        }

        public void Dispose()
        {
            if (_process != null)
            {
                _process.Dispose();
            }
        }
    }
}
