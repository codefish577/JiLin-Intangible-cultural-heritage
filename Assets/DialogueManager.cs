using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using DG.Tweening; // 新增：引用DoTween命名空间

public class DialogueManager : MonoBehaviour
{
    // 引用场景中的气泡和文本组件
    [Header("对话气泡")]
    public GameObject fengMengLongBubble; // 冯梦龙的卷轴气泡
    public GameObject chenKeBubble;       // 陈可老师的矩形气泡
    public Text fengMengLongText; // 冯梦龙台词文本（普通Text）
    public Text chenKeText;       // 陈可台词文本（普通Text）

    [Header("逐字显示配置")]
    public float typeSpeed = 0.05f; // 每个字的显示间隔（秒），越小越快
    public Ease typeEase = Ease.Linear; // 打字缓动效果（匀速最自然）

    [Header("角色形象（动态控制）")] // 新增：角色图片引用
    public Image fengMengLongImage;   // 冯梦龙的形象图片
    public Image chenKeImage;         // 陈可老师的形象图片

    [Header("图片动态配置")] // 新增：动效参数
    public float scaleRange = 0.05f; // 说话时缩放幅度（0.05=5%）
    public float animSpeed = 0.2f;   // 缩放动画速度
    public float alphaFade = 0.1f;   // 透明度波动幅度（可选）
    // 对话数据（角色+台词+显示时长）
    private struct DialogueLine
    {
        public bool isFengMengLong; // true=冯梦龙，false=陈可
        public string content;
        public float showTime; // 台词显示完后停留的时长（秒）
    }

    private DialogueLine[] dialogueLines;
    private int currentLineIndex = 0;
    
    private Tweener imgTweener; // 存储图片动画，方便停止

    void Start()
    {
        // 初始化对话内容
        dialogueLines = new DialogueLine[]
        {
            new DialogueLine{ isFengMengLong=true, content="陈可老师好，各位同学，老夫与大家又见面了。", showTime=0.5f },
            new DialogueLine{ isFengMengLong=false, content="先生辛苦了，这节课我们要继续学习您的白话短篇小说集《三言》，请跟我们聊聊《白娘子永镇雷峰塔》？", showTime=0.5f },
            new DialogueLine{ isFengMengLong=true, content="吾著《白娘子永镇雷峰塔》，意在借人妖故事喻世情伦理，不知此故事流传至今，可有新的演绎？", showTime=0.5f },
            new DialogueLine{ isFengMengLong=false, content="先生所著白蛇故事不仅在中国广为流传，更远播东亚各国，衍生出诸多独具特色的版本。", showTime=0.5f },
            new DialogueLine{ isFengMengLong=false, content="今日我们便邀请您一同探究，看一看白蛇故事在东亚的传播与改编，这背后暗藏着怎样的文化密码？", showTime=0.5f },
            new DialogueLine{ isFengMengLong=true, content="那老夫可要洗耳恭听了！", showTime=0.5f }
        };

        // 开始播放对话
        StartCoroutine(PlayDialogue());
    }
    void StartImageAnim(Image targetImage)
    {
        if (targetImage == null) return;

        // 停止原有动画（防止叠加）
        if (imgTweener != null && imgTweener.IsActive())
            imgTweener.Kill();

        // 方案A：缩放波动（模拟说话时的轻微晃动）
        imgTweener = targetImage.transform
            .DOScale(new Vector3(1 + scaleRange, 1 + scaleRange, 1), animSpeed)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo); // 无限循环，往返缩放（1→1.05→1→1.05...）

        // 可选：叠加透明度波动（更生动）
        // targetImage.DOFade(1 - alphaFade, animSpeed)
        //     .SetEase(Ease.InOutSine)
        //     .SetLoops(-1, LoopType.Yoyo)
        //     .SetLink(targetImage.gameObject);
    }

    // 停止图片动态效果，恢复默认状态
    void StopImageAnim(Image targetImage)
    {
        if (targetImage == null) return;

        // 停止动画并恢复初始缩放/透明度
        if (imgTweener != null)
            imgTweener.Kill();

        targetImage.transform.DOScale(Vector3.one, animSpeed); // 恢复原大小
        targetImage.DOFade(1f, animSpeed); // 恢复不透明
    }
    // 逐行播放对话的协程（新增逐字显示逻辑）
    IEnumerator PlayDialogue()
    {
        foreach (var line in dialogueLines)
        {
            // 1. 重置所有状态：隐藏气泡、停止图片动效、清空文本
            fengMengLongBubble.SetActive(false);
            chenKeBubble.SetActive(false);
            StopImageAnim(fengMengLongImage);
            StopImageAnim(chenKeImage);
            fengMengLongText.text = "";
            chenKeText.text = "";

            // 2. 确定当前角色
            Text targetText = line.isFengMengLong ? fengMengLongText : chenKeText;
            GameObject targetBubble = line.isFengMengLong ? fengMengLongBubble : chenKeBubble;
            Image targetImage = line.isFengMengLong ? fengMengLongImage : chenKeImage;

            // 3. 显示气泡 + 启动图片动效 + 逐字显示文本
            targetBubble.SetActive(true);
            StartImageAnim(targetImage); // 说话时启动图片动态

            float totalTypeTime = line.content.Length * typeSpeed;
            targetText.DOText(line.content, totalTypeTime)
                .SetEase(typeEase)
                .SetUpdate(true);

            // 4. 等待打字+停留时长
            yield return new WaitForSeconds(totalTypeTime + line.showTime);

            // 5. 停止图片动效
            StopImageAnim(targetImage);
        }

        // 对话结束后重置
        fengMengLongBubble.SetActive(false);
        chenKeBubble.SetActive(false);
        StopImageAnim(fengMengLongImage);
        StopImageAnim(chenKeImage);
    }

    // 可选：防止场景切换时DoTween动画残留
    void OnDestroy()
    {
        DOTween.KillAll();
    }
}