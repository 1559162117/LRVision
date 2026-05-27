using System.ComponentModel;

namespace Base
{
    /// <summary>
    /// 所有插件需要继承的抽象类
    /// </summary>
    [Serializable]
    public abstract class AbstractPlugin : BaseNotifyPropertyChanged
    {

        /// <summary>第一次运行</summary>
        public bool IsFristRun { set; get; } = true;

        private string _PluginIcon;

        /// <summary>对应流程名称</summary>
        public string FlowName { set; get; }

        /// <summary>对应节点名称</summary>
        public string NodeName { set; get; }



        /// <summary>插件名称</summary>
        public string PluginName { get; set; }
        /// <summary>插件图标对应的unicode字符</summary>
        public string PluginIcon
        {
            get => _PluginIcon;
            set
            {
                _PluginIcon = value;
                OnPropertyChanged();
            }
        }



        /// <summary>运行插件</summary>
        public abstract bool RunPlugin();

        /// <summary>打开插件对应的设置窗体</summary>
        public abstract void RunWindow();

        /// <summary>初始化模块参数 </summary>
        public virtual void Initialize()
        {

        }


        public BindingList<CameraBase> mCameraList;



    }
}
