using System;
using System.IO;
using System.Runtime.InteropServices;
using SkiaSharp;

namespace MinecraftSkinHelper
{
    /// <summary>
    /// Minecraft 皮肤模型类型
    /// </summary>
    public enum SkinModelType
    {
        /// <summary>经典（Steve）宽臂模型</summary>
        Classic,
        /// <summary>细手臂（Alex）模型</summary>
        Slim
    }

    /// <summary>
    /// 皮肤渲染方向
    /// </summary>
    public enum RenderFace
    {
        Front,
        Back,
        Left,
        Right
    }

    /// <summary>
    /// Minecraft 皮肤帮助器 - 全本地、跨平台、高性能
    /// </summary>
    public class SkinHelper : IDisposable
    {
        private SKBitmap _skin;
        private bool _isSlim;
        private bool _disposed;

        // ── 皮肤 UV 区域定义（基于64x64皮肤） ──────────────────────────────
        // 格式: (x, y, w, h)
        // 头部
        private static readonly SKRectI HeadFront = new(8, 8, 16, 16);
        private static readonly SKRectI HeadBack = new(24, 8, 32, 16);
        private static readonly SKRectI HeadLeft = new(0, 8, 8, 16);
        private static readonly SKRectI HeadRight = new(16, 8, 24, 16);
        private static readonly SKRectI HeadTop = new(8, 0, 16, 8);
        private static readonly SKRectI HeadBottom = new(16, 0, 24, 8);

        // 头部外层（帽子）
        private static readonly SKRectI HatFront = new(40, 8, 48, 16);
        private static readonly SKRectI HatBack = new(56, 8, 64, 16);
        private static readonly SKRectI HatLeft = new(32, 8, 40, 16);
        private static readonly SKRectI HatRight = new(48, 8, 56, 16);

        // 身体
        private static readonly SKRectI BodyFront = new(20, 20, 28, 32);
        private static readonly SKRectI BodyBack = new(32, 20, 40, 32);
        private static readonly SKRectI BodyLeft = new(16, 20, 20, 32);
        private static readonly SKRectI BodyRight = new(28, 20, 32, 32);

        // 身体外层
        private static readonly SKRectI BodyOutFront = new(20, 36, 28, 48);
        private static readonly SKRectI BodyOutBack = new(32, 36, 40, 48);

        // 左腿（64x64）
        private static readonly SKRectI LLegFront = new(4, 20, 8, 32);
        private static readonly SKRectI LLegBack = new(12, 20, 16, 32);
        private static readonly SKRectI LLegLeft = new(0, 20, 4, 32);
        private static readonly SKRectI LLegRight = new(8, 20, 12, 32);

        // 左腿外层
        private static readonly SKRectI LLegOutFront = new(4, 36, 8, 48);
        private static readonly SKRectI LLegOutBack = new(12, 36, 16, 48);

        // 右腿（64x64）
        private static readonly SKRectI RLegFront = new(20, 52, 24, 64);
        private static readonly SKRectI RLegBack = new(28, 52, 32, 64);
        private static readonly SKRectI RLegLeft = new(16, 52, 20, 64);
        private static readonly SKRectI RLegRight = new(24, 52, 28, 64);

        // 右腿外层
        private static readonly SKRectI RLegOutFront = new(4, 52, 8, 64);
        private static readonly SKRectI RLegOutBack = new(12, 52, 16, 64);

        // 左臂 Classic(4px宽) / Slim(3px宽)
        private static readonly SKRectI LArmFrontC = new(44, 20, 48, 32);
        private static readonly SKRectI LArmBackC = new(52, 20, 56, 32);
        private static readonly SKRectI LArmFrontS = new(44, 20, 47, 32);
        private static readonly SKRectI LArmBackS = new(51, 20, 54, 32);

        // 左臂外层
        private static readonly SKRectI LArmOutFrontC = new(44, 36, 48, 48);
        private static readonly SKRectI LArmOutBackC = new(52, 36, 56, 48);
        private static readonly SKRectI LArmOutFrontS = new(44, 36, 47, 48);
        private static readonly SKRectI LArmOutBackS = new(51, 36, 54, 48);

        // 右臂 Classic/Slim（64x64）
        private static readonly SKRectI RArmFrontC = new(36, 52, 40, 64);
        private static readonly SKRectI RArmBackC = new(44, 52, 48, 64);
        private static readonly SKRectI RArmFrontS = new(36, 52, 39, 64);
        private static readonly SKRectI RArmBackS = new(43, 52, 46, 64);

        // 右臂外层
        private static readonly SKRectI RArmOutFrontC = new(52, 52, 56, 64);
        private static readonly SKRectI RArmOutBackC = new(60, 52, 64, 64);
        private static readonly SKRectI RArmOutFrontS = new(52, 52, 55, 64);
        private static readonly SKRectI RArmOutBackS = new(59, 52, 62, 64);

        // ─────────────────────────────────────────────────────────────────────

        public SkinModelType ModelType { get; private set; }
        public int SkinWidth => _skin.Width;
        public int SkinHeight => _skin.Height;

        /// <summary>从文件路径加载皮肤</summary>
        public SkinHelper(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("皮肤文件不存在", filePath);

            using var stream = File.OpenRead(filePath);
            _skin = SKBitmap.Decode(stream)
                ?? throw new InvalidDataException("无法解码皮肤图像");

            NormalizeSkin();
            DetectModel();
        }

        /// <summary>从字节数组加载皮肤</summary>
        public SkinHelper(byte[] data)
        {
            _skin = SKBitmap.Decode(data)
                ?? throw new InvalidDataException("无法解码皮肤图像");
            NormalizeSkin();
            DetectModel();
        }

        /// <summary>从 Stream 加载皮肤</summary>
        public SkinHelper(Stream stream)
        {
            _skin = SKBitmap.Decode(stream)
                ?? throw new InvalidDataException("无法解码皮肤图像");
            NormalizeSkin();
            DetectModel();
        }

        // 旧版 64x32 皮肤升级到 64x64
        private void NormalizeSkin()
        {
            if (_skin.Height == 32 && _skin.Width == 64)
            {
                var newSkin = new SKBitmap(64, 64);
                using var canvas = new SKCanvas(newSkin);
                canvas.Clear(SKColors.Transparent);
                canvas.DrawBitmap(_skin, 0, 0);

                // 镜像复制腿/臂到右侧槽位（旧格式）
                MirrorRegion(canvas, _skin, 4, 16, 12, 32, 20, 48);  // 右腿 <- 左腿
                MirrorRegion(canvas, _skin, 40, 16, 48, 32, 24, 48); // 右臂 <- 左臂

                _skin.Dispose();
                _skin = newSkin;
            }
        }

        private static void MirrorRegion(SKCanvas dst, SKBitmap src,
            int sx, int sy, int sw, int sh, int dx, int dy)
        {
            int w = sw - sx, h = sh - sy;
            using var region = new SKBitmap(w, h);
            using var rc = new SKCanvas(region);
            rc.Clear(SKColors.Transparent);

            // 水平翻转绘制（SKMatrix 是值类型，无需 using）
            rc.Save();
            rc.Scale(-1, 1, w / 2f, 0);
            rc.DrawBitmap(src, SKRect.Create(sx, sy, w, h), SKRect.Create(0, 0, w, h));
            rc.Restore();

            dst.DrawBitmap(region, dx, dy);
        }

        // 检测 Slim 模型：检查右臂区域第4列是否完全透明
        private void DetectModel()
        {
            bool allTransparent = true;
            for (int y = 52; y < 64 && allTransparent; y++)
            {
                var px = _skin.GetPixel(39, y);
                if (px.Alpha != 0) allTransparent = false;
            }
            _isSlim = allTransparent;
            ModelType = _isSlim ? SkinModelType.Slim : SkinModelType.Classic;
        }

        // ── 公共 API ─────────────────────────────────────────────────────────

        /// <summary>获取头部头像（含帽子），输出 size×size 像素图像</summary>
        public SKBitmap GetHeadAvatar(int size = 64, bool includeHat = true)
        {
            var bmp = new SKBitmap(size, size, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(bmp);
            canvas.Clear(SKColors.Transparent);

            DrawRegion(canvas, HeadFront, 0, 0, size, size);
            if (includeHat)
                DrawRegion(canvas, HatFront, 0, 0, size, size);

            return bmp;
        }

        /// <summary>获取全身正面/背面渲染图</summary>
        public SKBitmap GetFullBody(RenderFace face = RenderFace.Front,
                                     int scale = 4, bool includeOuter = true)
        {
            // 标准布局：8×8 头，8×4 躯干，4×12 腿/臂
            // Canvas: 16 wide × 32 tall（单位像素，乘scale）
            bool isFront = face == RenderFace.Front;
            int W = 16 * scale, H = 32 * scale;

            var bmp = new SKBitmap(W, H, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(bmp);
            canvas.Clear(SKColors.Transparent);

            int armW = _isSlim ? 3 : 4;

            if (isFront)
            {
                // 左臂
                DrawRegion(canvas, LArmFrontC, 0, 8 * scale, armW * scale, 12 * scale, flip: !isFront);
                // 头
                DrawRegion(canvas, HeadFront, 4 * scale, 0, 8 * scale, 8 * scale);
                // 身体
                DrawRegion(canvas, BodyFront, 4 * scale, 8 * scale, 8 * scale, 12 * scale);
                // 右腿
                DrawRegion(canvas, RLegFront, 4 * scale, 20 * scale, 4 * scale, 12 * scale);
                // 左腿
                DrawRegion(canvas, LLegFront, 8 * scale, 20 * scale, 4 * scale, 12 * scale);
                // 右臂
                DrawRegion(canvas, RArmFrontC, (4 + 8) * scale, 8 * scale, armW * scale, 12 * scale);

                if (includeOuter)
                {
                    DrawRegion(canvas, HatFront, 4 * scale, 0, 8 * scale, 8 * scale);
                    DrawRegion(canvas, BodyOutFront, 4 * scale, 8 * scale, 8 * scale, 12 * scale);
                    DrawRegion(canvas, LArmOutFrontC, 0, 8 * scale, armW * scale, 12 * scale);
                    DrawRegion(canvas, RArmOutFrontC, (4 + 8) * scale, 8 * scale, armW * scale, 12 * scale);
                    DrawRegion(canvas, LLegOutFront, 8 * scale, 20 * scale, 4 * scale, 12 * scale);
                    DrawRegion(canvas, RLegOutFront, 4 * scale, 20 * scale, 4 * scale, 12 * scale);
                }
            }
            else // Back
            {
                DrawRegion(canvas, RArmBackC, 0, 8 * scale, armW * scale, 12 * scale);
                DrawRegion(canvas, HeadBack, 4 * scale, 0, 8 * scale, 8 * scale);
                DrawRegion(canvas, BodyBack, 4 * scale, 8 * scale, 8 * scale, 12 * scale);
                DrawRegion(canvas, LLegBack, 4 * scale, 20 * scale, 4 * scale, 12 * scale);
                DrawRegion(canvas, RLegBack, 8 * scale, 20 * scale, 4 * scale, 12 * scale);
                DrawRegion(canvas, LArmBackC, (4 + 8) * scale, 8 * scale, armW * scale, 12 * scale);

                if (includeOuter)
                {
                    DrawRegion(canvas, HatBack, 4 * scale, 0, 8 * scale, 8 * scale);
                    DrawRegion(canvas, BodyOutBack, 4 * scale, 8 * scale, 8 * scale, 12 * scale);
                    DrawRegion(canvas, RArmOutBackC, 0, 8 * scale, armW * scale, 12 * scale);
                    DrawRegion(canvas, LArmOutBackC, (4 + 8) * scale, 8 * scale, armW * scale, 12 * scale);
                    DrawRegion(canvas, LLegOutBack, 4 * scale, 20 * scale, 4 * scale, 12 * scale);
                    DrawRegion(canvas, RLegOutBack, 8 * scale, 20 * scale, 4 * scale, 12 * scale);
                }
            }

            return bmp;
        }

        /// <summary>获取皮肤某个部位的原始贴图区域</summary>
        public SKBitmap GetPartRaw(SkinPart part)
        {
            var rect = GetPartRect(part);
            return ExtractRegion(rect);
        }

        /// <summary>获取并拼合前后全身对比图（左正面，右背面）</summary>
        public SKBitmap GetFrontBackComparison(int scale = 4, bool includeOuter = true)
        {
            using var front = GetFullBody(RenderFace.Front, scale, includeOuter);
            using var back = GetFullBody(RenderFace.Back, scale, includeOuter);

            int gap = 8 * scale;
            var bmp = new SKBitmap(front.Width * 2 + gap, front.Height);
            using var canvas = new SKCanvas(bmp);
            canvas.Clear(SKColors.Transparent);
            canvas.DrawBitmap(front, 0, 0);
            canvas.DrawBitmap(back, front.Width + gap, 0);
            return bmp;
        }

        /// <summary>保存渲染结果到 PNG 文件</summary>
        public static void SavePng(SKBitmap bitmap, string outputPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            using var img = SKImage.FromBitmap(bitmap);
            using var data = img.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = File.OpenWrite(outputPath);
            data.SaveTo(stream);
        }

        /// <summary>将渲染结果编码为 PNG 字节数组</summary>
        public static byte[] ToPngBytes(SKBitmap bitmap)
        {
            using var img = SKImage.FromBitmap(bitmap);
            using var data = img.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        // ── 私有辅助 ──────────────────────────────────────────────────────────

        private void DrawRegion(SKCanvas canvas, SKRectI srcRect,
            int dx, int dy, int dw, int dh, bool flip = false)
        {
            var src = new SKRect(srcRect.Left, srcRect.Top, srcRect.Right, srcRect.Bottom);
            var dst = new SKRect(dx, dy, dx + dw, dy + dh);

            if (flip)
            {
                canvas.Save();
                canvas.Scale(-1, 1, dx + dw / 2f, 0);
            }

            canvas.DrawBitmap(_skin, src, dst, new SKPaint
            {
                FilterQuality = SKFilterQuality.None, // 像素艺术保持清晰
                IsAntialias = false
            });

            if (flip) canvas.Restore();
        }

        private void DrawRegion(SKCanvas canvas, SKRectI srcRect,
            float dx, float dy, float dw, float dh, bool flip = false)
            => DrawRegion(canvas, srcRect, (int)dx, (int)dy, (int)dw, (int)dh, flip);

        private SKBitmap ExtractRegion(SKRectI rect)
        {
            int w = rect.Right - rect.Left, h = rect.Bottom - rect.Top;
            var bmp = new SKBitmap(w, h);
            using var canvas = new SKCanvas(bmp);
            canvas.DrawBitmap(_skin, new SKRect(rect.Left, rect.Top, rect.Right, rect.Bottom),
                                     new SKRect(0, 0, w, h));
            return bmp;
        }

        private SKRectI GetPartRect(SkinPart part) => part switch
        {
            SkinPart.HeadFront => HeadFront,
            SkinPart.HeadBack => HeadBack,
            SkinPart.HeadLeft => HeadLeft,
            SkinPart.HeadRight => HeadRight,
            SkinPart.HeadTop => HeadTop,
            SkinPart.HeadBottom => HeadBottom,
            SkinPart.HatFront => HatFront,
            SkinPart.HatBack => HatBack,
            SkinPart.BodyFront => BodyFront,
            SkinPart.BodyBack => BodyBack,
            SkinPart.BodyLeft => BodyLeft,
            SkinPart.BodyRight => BodyRight,
            SkinPart.LeftArmFront => _isSlim ? LArmFrontS : LArmFrontC,
            SkinPart.LeftArmBack => _isSlim ? LArmBackS : LArmBackC,
            SkinPart.RightArmFront => _isSlim ? RArmFrontS : RArmFrontC,
            SkinPart.RightArmBack => _isSlim ? RArmBackS : RArmBackC,
            SkinPart.LeftLegFront => LLegFront,
            SkinPart.LeftLegBack => LLegBack,
            SkinPart.RightLegFront => RLegFront,
            SkinPart.RightLegBack => RLegBack,
            _ => throw new ArgumentOutOfRangeException(nameof(part))
        };

        public void Dispose()
        {
            if (!_disposed)
            {
                _skin?.Dispose();
                _disposed = true;
            }
        }
    }

    /// <summary>皮肤部位枚举</summary>
    public enum SkinPart
    {
        HeadFront, HeadBack, HeadLeft, HeadRight, HeadTop, HeadBottom,
        HatFront, HatBack,
        BodyFront, BodyBack, BodyLeft, BodyRight,
        LeftArmFront, LeftArmBack,
        RightArmFront, RightArmBack,
        LeftLegFront, LeftLegBack,
        RightLegFront, RightLegBack
    }
}