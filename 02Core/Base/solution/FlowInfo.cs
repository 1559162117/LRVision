using HalconDotNet;
using Loger;
using Newtonsoft.Json;
using System.Windows.Media.Animation;
using System.Xml.Linq;

namespace Base
{

    /// <summary>
    /// 流程信息类
    /// </summary>
    public class FlowInfo
    {

      //  private AutoResetEvent autoReset = new(false);

        /// <summary>流程运行时间</summary>
        public double CostTime { get; set; }
        /// <summary>流程名称</summary>
        public string FlowName { get; set; }
        /// <summary>流程ID</summary>
        public int FlowId { get; set; } // 流程ID

        /// <summary>当前流程下模块集合</summary>
        public List<FlowNodeInfo> FlowNodes { get; set; } = new();

       // private HImage _Image = new();

        /// <summary>流程结束后显示的图像</summary>
        [JsonIgnore]
        public HImage H_Image = new();
        //{
        //    set { _Image = value; autoReset.Set(); }
        //    get { autoReset.WaitOne(5000); autoReset.Reset(); return _Image; }
        //}

        /// <summary>当前流程下所有插件模块外放的参数</summary>
        public List<Variable> VarModule { set; get; } = [];

        private bool _IsRunning;
        /// <summary>流程执行中 </summary>
        [JsonIgnore]
        public bool IsRunning
        {
            set => _IsRunning = value;
            get
            {
                lock (this)
                {
                    return _IsRunning;
                }
            }
        }


        /// <summary>
        /// 执行模式
        /// </summary>
        [JsonIgnore]
        public RunMode mRunMode = RunMode.停止执行;
        private Thread mThread;
        /// <summary>
        /// 定义流程执行信号对象
        /// </summary>
        private AutoResetEvent mAutoResetEvent = new AutoResetEvent(false);
        /// <summary>
        /// 线程状态
        /// </summary>
        private bool mThreadStatus = false;




        public FlowInfo()
        {
            // 创建当前流程执行的线程
            mThread = new Thread(FlowProcessHandle);
            // 设置后台线程
            mThread.IsBackground = true;
            // 启动线程
            mThread.Start();
        }

        public void Start()
        {
            mThreadStatus = true;
            mAutoResetEvent.Set();
        }

        public void Stop()
        {
            mThreadStatus = false;
        }

        private void FlowProcessHandle(object obj)
        {

            while (true)
            {
                if (!mThreadStatus)
                {
                    mAutoResetEvent.WaitOne(); // 阻塞线程执行，等待信号激活
                }
                else
                {
                    IsRunning = true;
                    ///开始执行
                    ///1.先将所有插件状态设置常态
                    FlowNodes.Select(x => x.State = NodeState.None);

                    ////////////////// 执行当前流程的逻辑//////////////////////
                    //1、提取每个流程节点管理的插件对象并封装为集合
                    // var pluginList = FlowNodes.Select(x => x.Plugin).ToList();
                    // 创建并启动流程计时器对象
                    var flowTimer = new HTimer(true);


                    // 遍历所有插件并执行
                    foreach (var node in FlowNodes)
                    {

                        //这个计时要重写，先放着
                        node.Timer.Restart();


                        try
                        {
                            // 判断插件是否可用并且项目是否停止
                            if (node.Enable && !Project.IsStop)
                            {
                                // 运行插件
                                node.State = node.Plugin.RunPlugin() ? NodeState.OK : NodeState.NG;
                            }

                            node.Timer.Stop();
                            // 执行插件执行的时间
                            node.CostTime = node.Timer.ElapsedMilliseconds;
                            if (node.State == NodeState.NG)
                            {
                                break;
                            }
                        }
                        catch (Exception ex)
                        {
                            mThreadStatus = false;
                            Logger.AddLog($"错误：{ex.Message}", eMsgType.Error, false);
                            node.Timer.Stop();
                            node.State = NodeState.NG;
                            break;
                        }

                    }
                    //显示获取图像
                    for (int i = FlowNodes.Count - 1; i > -1; i--)
                    {
                        if (!FlowNodes[i].Enable || FlowNodes[i].State != NodeState.OK) continue;
                        //判断这个流程是否包含HImage图像，有就显示，并且显示最后一张图像
                        var variable = VarModule.FindLast(c => c.ModuleName == FlowNodes[i].NodeName && c.VarType == VariableType.HImage);
                        if (variable != null)
                        {
                            try
                            {
                                H_Image = (HImage)variable.VarValue;
                                break;
                            }
                            catch (Exception)
                            {

                            }
                           
                        }
                    }
                    flowTimer.Stop();
                    CostTime = flowTimer.GetMilliSecond;
                    IsRunning = false;
                    // 解除线程阻塞
                    //  Application.DoEvents();
                    // 判断是否为单次执行，如果是单次执行，就应该停止
                    if (mRunMode == RunMode.单次执行)
                    {
                        Stop();
                    }
                }

            }
        }
    }
}
