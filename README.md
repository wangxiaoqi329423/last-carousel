# 末班旋转木马 · The Last Carousel

**双时空合作解谜游戏**　·　Unity 2022.3　·　C#　·　Blender　·　本地双人 / 单人

> 「你敲两下，我就知道是你。」

两位好友钻进了闭园十年的星梦游乐园。木马转完一圈，二号马上只剩一根晃动的缰绳。手机失去了信号，却还能给对方发 QQ。一个人看见满地灰烬，另一个人站在售票口，前面排着长队。

这是一款 3D 游戏设计课程作品。两名玩家在同一台电脑上探索不同年份的游乐园，交换各自能看到的线索。故事共九章，支持切换到单人模式，由程序控制另一位角色。

**[在线试玩 3D 序章](https://wangxiaoqi329423.github.io/last-carousel/)**　·　**[下载 Windows 完整九章](https://github.com/wangxiaoqi329423/last-carousel/releases/latest)**　·　[单人操作](单人试玩说明.md)　·　[双人操作](双人游玩说明.md)　·　[素材与权利说明](CREDITS.md)

网页版用 Three.js 加载从 Unity 工程提取的两套园区模型，将前两章改编为单人互动序章。拖动画面环视木马，替两人选座，再切换时空给对方发送检票线索。支持鼠标和触屏，约两分钟可完成。自由探索、设施乘坐和本地双人请使用 Windows 版。

## 开始游玩

下载 Release 中的 `LastCarousel-Windows-x64.zip`，完整解压后双击 `Play/LastCarousel.exe`。无需安装 Unity。想录制展示视频，可使用压缩包中的 `录屏启动 - 1080p 30帧.cmd`，它会降低部分特效开销，录制软件需自行开启。

| 操作 | 单人 / 玩家 A | 本地玩家 B |
| --- | --- | --- |
| 移动、加速 | WASD、左 Shift | 方向键、右 Alt |
| 转向 | 鼠标或触控板 | Page Up / Page Down |
| 确认、退出互动、切换 | E / F / Q | 回车 / 右 Shift / 右 Ctrl |
| QQ、地图、相册 | R / T / G | 退格 / 斜杠 / 句点 |

主菜单按 **1 / 2** 选择单人角色，按 **3** 选择双人分屏。按 **E** 从头入园。有存档时可用上下键选择章节，再按 **Q** 重玩。支持双手柄。按 Esc 查看拾物册，按 F10 隐藏探索提示。

## 值得一试的三个片段

- **同一座站台，两张不同的票。** 登上过山车后打开游戏内的 QQ，把检票信息发给对方，再依据收到的图案选择轨道。QQ 为本地剧情模拟，无需账号或网络。
- **隔着十年开灯。** 在鬼屋奔跑时，开关控制的是同伴那一侧的门。停下来回头确认她的位置，可能比一味向前跑更快。
- **两个人的合影。** 在照相馆选相框和姿势，按取件单重拍。游戏会把过去与现在的照片放在一起，照片边角也藏着线索。

## 工程导览

| 设计问题 | 实现与入口 |
| --- | --- |
| 两个时空如何共享关卡进度 | [章节判定](Assets/Core/Chapters.cs) 与 [合作谜题](Assets/Core/LinkPuzzle.cs) 将双人状态归入同一组过关条件 |
| 单人如何完成双人关卡 | [同伴控制](Assets/SoloPartner.cs) 负责跟随、登乘与配合，使用相同的互动和关卡判定 |
| 如何保留双人独立视角 | [镜头控制](Assets/Simulation/PlayerView.cs) 与 [剧情镜头](Assets/ParkDialogue.cs) 协调探索分屏和共读画面 |
| 如何更换模型、调整动作 | [模型装配](Assets/Presentation/ModelPresenter.cs) 将外观和互动锚点分开；[跑步网格](Assets/Editor/SundayStride.cs) 在导入时生成，运行时按移动距离插值 |
| 如何回归测试 | [剧情流程](Assets/ParkCheck.cs) 覆盖章节恢复、错误选择、两人协作和结局，[跑步测试](Assets/ArtCheck.cs) 检查起停与跟拍 |

## 本地构建

网页源码在 [docs](docs) 中。可在项目根目录执行 `python -m http.server 8080 --directory docs`，再用现代浏览器访问 `http://localhost:8080/`。以下为 Unity 桌面版的构建步骤。

1. 克隆仓库，在 Unity Hub 添加仓库根目录。开发版本为 **Unity 2022.3.62f3c1**，安装 Windows Build Support。首轮导入会生成两套园区网格和角色动作缓存。
2. 打开 `Assets/Starfall.unity`，按 Play。场景在运行时装配，在编辑器里看到的初始场景比较空。
3. 也可以在 Windows 的 PowerShell 中，从项目根目录运行以下命令。

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\2022.3.62f3c1\Editor\Unity.exe'
& $unity -batchmode -nographics -quit -projectPath "$PWD" -executeMethod ParkBuild.Run -logFile "$PWD\build.log"
```

构建日志出现 `STARFALL_BUILD_OK` 后，运行以下任意一条测试命令。测试会自动退出。

```powershell
.\Play\LastCarousel.exe -storyCheck -logFile "$PWD\story.log"
.\Play\LastCarousel.exe -captureMode -strideCheck -strideProfile -logFile "$PWD\stride.log"
```

成功标记分别是 `PARK_CHECK_OK` 与 `STRIDE_CHECK failures=0`。帧耗测试不含录屏编码开销。

## 范围与限制

本项目支持同机合作，未实现网络联机。海盗船为观赏设施。部分乘坐动作、衣物与发梢可能有局部穿插。仓库保留可导入的 Unity 工程与游戏资源，未包含原始参考照片、建模草稿、课程文件及本机缓存。

源码供课程评审及作品集查阅，暂未授予额外复用许可。详见 [CREDITS.md](CREDITS.md)。
