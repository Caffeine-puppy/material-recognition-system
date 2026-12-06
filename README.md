# 物料识别系统

基于 C#、Windows Forms 和 MVTec HALCON 的物料字符识别练习项目。程序可以采集工业相机画面或打开本地图片，对选定区域进行字符分割，并识别数字 `0–9` 和大写英文字母 `A–Z`。

## 项目结构

| 项目 | 用途 |
| --- | --- |
| `HalconOCRApp` | 图像采集、ROI 框选、字符分割和 OCR 结果显示。 |
| `HalconSmartControlDemo` | 演示 `HSmartWindowControl` 的图像加载、缩放、平移和矩形 ROI。 |

## 运行环境

- Windows、Visual Studio 2022（安装「使用 .NET 的桌面开发」工作负载）和 .NET 8 SDK。
- 两个项目通过 NuGet 引用 `MVTec.HalconDotNet-Windows`（`24050.0.0`）。运行时需要可用的 HALCON 24.05 环境和许可。
- OCR 使用 HALCON 的 `Industrial_0-9A-Z_NoRej.omc` 分类器。请确保 HALCON 能找到该文件。
- 使用相机采集时，需要兼容 GigE Vision 的工业相机和 HALCON `GigEVision2` 采集接口。默认连接第一台可访问的相机。如果相机与采集网卡不在同一子网，可在启动程序前在本机设置环境变量 `MATERIAL_OCR_GIGE_OPTIONS`，填入 HDevelop 图像采集助手提供的 `force_ip=...` 建议值。具体格式见 [MVTec GigEVision2 文档](https://www.mvtec.com/fileadmin/Redaktion/mvtec.com/06_downloads/interfaces/hAcqGigEVision2.html)。

## 快速开始

1. 用 Visual Studio 打开 `物料识别.sln`，还原 NuGet 包，将 `HalconOCRApp` 设为启动项目并运行。
2. 点击「加载本地采集的图像」，打开一张含有清晰字符的图片。使用相机时，先连接相机，再点击「抓图拍照」。
3. 点击「绘制ROI识别区」，在图像上框选包含字符的矩形区域。
4. 点击「处理识别区域」，等待程序完成灰度转换、中值滤波、阈值分割、形态学开运算、连通域提取和字符排序。
5. 点击「识别并显示结果」，在窗口底部查看识别出的字符。

当前阈值和形态学参数写在 `HalconOCRApp/MainForm.cs` 中。光照、背景或字符尺寸变化时，可以按实际图像调整。
