# 🎮 MinecraftSkinHelper

> 全本地运行 · 跨平台 · 高性能 · 零网络依赖

基于 **SkiaSharp** 的 Minecraft 皮肤处理库，支持 Windows / Linux / macOS，无需任何第三方 API。

---

## 功能一览

| 功能 | API |
|------|-----|
| 头部头像（含/不含帽子） | `GetHeadAvatar(size, includeHat)` |
| 全身正面渲染 | `GetFullBody(RenderFace.Front, scale)` |
| 全身背面渲染 | `GetFullBody(RenderFace.Back, scale)` |
| 正背对比图 | `GetFrontBackComparison(scale)` |
| 单部位原始贴图 | `GetPartRaw(SkinPart.xxx)` |
| 圆形头像 | `SkinRenderer.GetRoundAvatar(helper, size)` |
| 圆角头像 | `SkinRenderer.GetRoundedAvatar(helper, size, radius)` |
| 带背景色头像 | `SkinRenderer.GetAvatarWithBackground(helper, color, size)` |
| 部位网格预览图 | `SkinRenderer.GetSkinAtlas(helper, scale)` |
| 像素放大 | `SkinRenderer.PixelScale(bitmap, scale)` |
| 自动检测 Steve/Alex | `helper.ModelType` |
| 旧版 64×32 皮肤兼容 | 自动升级 |
| 保存为 PNG | `SkinHelper.SavePng(bitmap, path)` |
| 转为 PNG 字节数组 | `SkinHelper.ToPngBytes(bitmap)` |

---

## 快速上手

### 安装依赖

```xml
<!-- .csproj -->
<PackageReference Include="SkiaSharp"                          Version="2.88.7" />
<PackageReference Include="SkiaSharp.NativeAssets.Linux"       Version="2.88.7" />
<PackageReference Include="SkiaSharp.NativeAssets.macOS"       Version="2.88.7" />
<PackageReference Include="SkiaSharp.NativeAssets.Win32"       Version="2.88.7" />
```

### 基础用法

```csharp
using MinecraftSkinHelper;

// 从文件加载（也支持 byte[] 和 Stream）
using var helper = new SkinHelper("steve.png");

Console.WriteLine(helper.ModelType); // Classic 或 Slim

// 获取 64px 头像
using var head = helper.GetHeadAvatar(64);
SkinHelper.SavePng(head, "avatar.png");

// 全身正面（scale=8 → 128×256px）
using var front = helper.GetFullBody(RenderFace.Front, scale: 8);
SkinHelper.SavePng(front, "front.png");

// 正背对比
using var compare = helper.GetFrontBackComparison(scale: 8);
SkinHelper.SavePng(compare, "compare.png");

// 获取字节数组（用于 HTTP 响应、数据库存储等）
byte[] png = SkinHelper.ToPngBytes(head);
```

### 高级渲染

```csharp
// 圆形头像（SNS 用）
using var round = SkinRenderer.GetRoundAvatar(helper, 128);

// 圆角头像（App 图标风格）
using var rounded = SkinRenderer.GetRoundedAvatar(helper, 128, cornerRadius: 20f);

// 带背景色头像
using var withBg = SkinRenderer.GetAvatarWithBackground(
    helper, SKColors.CornflowerBlue, size: 128, padding: 10);

// 皮肤部位网格预览
using var atlas = SkinRenderer.GetSkinAtlas(helper, scale: 6);

// 单独提取部位贴图
using var leftArm = helper.GetPartRaw(SkinPart.LeftArmFront);
```

### CLI 工具用法

```bash
dotnet run -- steve.png ./output
```

输出：
```
output/
├── head_avatar.png       # 64px 头像
├── head_avatar_128.png   # 128px 头像
├── full_front.png        # 全身正面
├── full_back.png         # 全身背面
├── comparison.png        # 正背对比
├── part_HeadFront.png
├── part_BodyFront.png
└── ...（10 个部位图）
```

---

## 皮肤坐标系（UV Map）

```
64×64 皮肤标准布局：

  0         8        16        24        32        40        48        56  64
0 ┌────────┬────────┬────────┬────────┬────────┬────────┬────────┬────────┐
  │ HeadT  │ HeadBt │        │        │ HatTop │ HatBot │        │        │
8 ├────────┼────────┼────────┼────────┼────────┼────────┼────────┼────────┤
  │ HeadL  │ HeadFr │ HeadRt │ HeadBk │ HatL   │ HatFr  │ HatRt  │ HatBk  │
16├────────┴────────┴────────┴────────┼────────┴────────┴────────┴────────┤
  │ LLeg   │ Body                    │ LArmC  (LeftArm 4px classic)       │
20│ Front  │ Front  ...               │                                   │
32├────────┬────────┬────────┬────────┼────────┬────────┬────────┬────────┤
  │ LLegOL │ BodyOL │        │        │ LArmOL │        │        │        │
48├────────┴────────┴────────┴────────┴────────┴────────┴────────┴────────┤
  │ RLeg Front/...                   │ RArm Front/...                     │
64└──────────────────────────────────┴──────────────────────────────────-─┘
```

---

## 项目结构

```
MinecraftSkinHelper/
├── SkinHelper.cs      # 核心：加载、检测、裁切、渲染
├── SkinRenderer.cs    # 高级：圆角、背景、图集
├── Program.cs         # CLI 演示入口
└── MinecraftSkinHelper.csproj
```

---

## 性能说明

- 使用 SkiaSharp (Google Skia) 原生图形引擎，零托管 GDI/WPF 依赖
- 所有操作在内存中完成，无临时文件
- 使用 `FilterQuality.None` 保持像素艺术清晰度
- 实现 `IDisposable`，无内存泄漏

---

## 许可

MIT
