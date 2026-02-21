using System;
using System.IO;
using MinecraftSkinHelper;

// ─── 快速演示 CLI ───────────────────────────────────────────────────────────
if (args.Length < 1)
{
    Console.WriteLine("用法: SkinHelper <皮肤.png> [输出目录]");
    Console.WriteLine("示例: SkinHelper steve.png ./output");
    return 1;
}

string skinPath = args[0];
string outputDir = args.Length >= 2 ? args[1] : "./output";
Directory.CreateDirectory(outputDir);

Console.WriteLine($"加载皮肤: {skinPath}");

using var helper = new SkinHelper(skinPath);

Console.WriteLine($"模型类型: {helper.ModelType}");
Console.WriteLine($"皮肤尺寸: {helper.SkinWidth}×{helper.SkinHeight}");

// 1. 头像（64px）
using (var avatar = helper.GetHeadAvatar(64))
    SkinHelper.SavePng(avatar, Path.Combine(outputDir, "head_avatar.png"));
Console.WriteLine("✓ head_avatar.png");

// 2. 头像（128px 高清）
using (var avatar2x = helper.GetHeadAvatar(128))
    SkinHelper.SavePng(avatar2x, Path.Combine(outputDir, "head_avatar_128.png"));
Console.WriteLine("✓ head_avatar_128.png");

// 3. 正面全身（scale=8）
using (var front = helper.GetFullBody(RenderFace.Front, scale: 8))
    SkinHelper.SavePng(front, Path.Combine(outputDir, "full_front.png"));
Console.WriteLine("✓ full_front.png");

// 4. 背面全身
using (var back = helper.GetFullBody(RenderFace.Back, scale: 8))
    SkinHelper.SavePng(back, Path.Combine(outputDir, "full_back.png"));
Console.WriteLine("✓ full_back.png");

// 5. 正背对比图
using (var compare = helper.GetFrontBackComparison(scale: 8))
    SkinHelper.SavePng(compare, Path.Combine(outputDir, "comparison.png"));
Console.WriteLine("✓ comparison.png");

// 6. 各部位原始贴图
var parts = new[]
{
    SkinPart.HeadFront, SkinPart.HeadBack, SkinPart.HeadLeft, SkinPart.HeadRight,
    SkinPart.BodyFront, SkinPart.BodyBack,
    SkinPart.LeftArmFront, SkinPart.RightArmFront,
    SkinPart.LeftLegFront, SkinPart.RightLegFront
};

foreach (var part in parts)
{
    using var partBmp = helper.GetPartRaw(part);
    SkinHelper.SavePng(partBmp, Path.Combine(outputDir, $"part_{part}.png"));
    Console.WriteLine($"✓ part_{part}.png");
}

Console.WriteLine($"\n全部输出到: {Path.GetFullPath(outputDir)}");
return 0;
