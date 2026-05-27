using Newtonsoft.Json;
using System.IO;
using System.Windows;

namespace Base
{
    /// <summary>
    /// 当前解决方案类
    /// </summary>
    [Serializable]
    public class Project
    {
        #region 单例模式

        private static Project _Instance = null;
        public static Project Ins
        {
            set { _Instance = value; }
            get
            {
                return _Instance;
            }
        }

        #endregion


        /// <summary>急速模式</summary>
        public bool IsQuickness { set; get;}
        public string ProjectName { get; set; }
        public string SavePath { get; set; }
        public bool ProjectSave { get; set; }
        /// <summary>
        // 系统变量
        /// </summary>
        public List<Variable> SysVar { get; set; } = new List<Variable>();
        /// <summary>
        /// 流程对象集合
        /// </summary>
        public List<FlowInfo> FlowInfos = new List<FlowInfo>();

        /// <summary>
        /// 相机列表集合
        /// </summary>
        public List<CameraBase> mCameraList = new List<CameraBase>();
        /// <summary>
        /// 停止标志
        /// </summary>
        public static bool IsStop = true;
        /// <summary>
        /// 执行模式
        /// </summary>
        public RunMode mRunMode = RunMode.停止执行;

       

        /// <summary>
        /// 根据流程编号获取流程对象
        /// </summary>
        /// <param name="fid"></param>
        /// <returns></returns>
        public FlowInfo GetFlowInfoById(int fid)
        {
            return FlowInfos.FirstOrDefault(f => f.FlowId == fid);
        }



        private Project()
        {
        }



        /// <summary>
        /// 创建项目
        /// </summary>
        /// <returns></returns>
        public static void CreateProject()
        {
            _Instance = new();
        }

        /// <summary>创建流程 </summary>
        /// <returns>流程ID</returns>
        public int CreateFlow()
        {
            try
            {
                int flowId = 1; // 定义流程ID
                // 获取流程的名称集合
                var flowNames = FlowInfos.Select(f => f.FlowName).ToList();
                // 获取流程唯一编号
                while (true)
                {
                    if (!flowNames.Contains($"流程{flowId}"))
                    {
                        break;
                    }
                    flowId++;
                }
                // 创建流程对象
                var flowInfo = new FlowInfo
                {
                    FlowName = $"流程{flowId}",
                    FlowId = flowId
                };
                // 添加到集合中
                FlowInfos.Add(flowInfo);

                return flowId;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"创建项目异常，{ex.Message}");
            }

            return -1;
        }


        /// <summary>
        /// 根据流程名称获取流程对象
        /// </summary>
        /// <param name="flowName"></param>
        /// <returns></returns>
        public FlowInfo GetFlowInfoByName(string flowName)
        {
            return FlowInfos.FirstOrDefault(f => f.FlowName == flowName);
        }

        /// <summary>
        /// 保存项目
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="currentProject"></param>
        public void SaveProject(string fileName)
        {
            try
            {
                // 序列化设置（保存类型信息）
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto
                };
                string json = JsonConvert.SerializeObject(this, settings);
                File.WriteAllText(fileName, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存项目异常, {ex.Message}");
            }
        }

        #region 单个流程执行操作
        public void OnceRun(int index)
        {
            IsStop = false;
            // 根据流程编号查询对应流程对象
            var flowInfo = FlowInfos.FirstOrDefault(f => f.FlowId == index + 1);
            // 设置执行模式
            flowInfo.mRunMode = RunMode.单次执行;
            // 启动流程线程
            flowInfo.Start();
        }

        public void CoutinueRun(int index)
        {
            IsStop = false;
            // 根据流程编号查询对应流程对象
            var flowInfo = FlowInfos.FirstOrDefault(f => f.FlowId == index + 1);
            // 设置执行模式
            flowInfo.mRunMode = RunMode.循环执行;
            // 启动流程线程
            flowInfo.Start();
        }

        public void Stop(int index)
        {
            IsStop = true;
            // 根据流程编号查询对应流程对象
            var flowInfo = FlowInfos.FirstOrDefault(f => f.FlowId == index + 1);
            // 设置执行模式
            flowInfo.mRunMode = RunMode.停止执行;
            // 启动流程线程
            flowInfo.Stop();
        }
        #endregion

    }

    /// <summary>ECom操作：加载，增加，删除</summary>
    public enum EComType
    {
        Add, Load, Remov, Clear
    }

    [Serializable]
    // 运行模式枚举
    public enum RunMode
    {
        单次执行,
        循环执行,
        停止执行,
        主动执行
    }
}
