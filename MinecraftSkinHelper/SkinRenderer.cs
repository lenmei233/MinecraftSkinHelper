using System;
using SkiaSharp;

namespace MinecraftSkinHelper
{
    /// <summary>
    /// 高级渲染器 - 提供放大、圆角头像、带背景等效果
    /// </summary>
    public static class SkinRenderer
    {
        /// <summary>生成圆形头像（适合社交媒体）</summary>
        public static SKBitmap GetRoundAvatar(SkinHelper helper, int size = 128, bool includeHat = true)
        {
            using var square = helper.GetHeadAvatar(size, includeHat);

            var result = new SKBitmap(size, size, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(result);
            canvas.Clear(SKColors.Transparent);

            using var path = new SKPath();
            path.AddOval(new SKRect(0, 0, size, size));
            canvas.ClipPath(path, antialias: true);
            canvas.DrawBitmap(square, 0, 0);

            return result;
        }

        /// <summary>生成带背景色的头像</summary>
        public static SKBitmap GetAvatarWithBackground(SkinHelper helper,
            SKColor background, int size = 128, bool includeHat = true, int padding = 8)
        {
            var result = new SKBitmap(size, size, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(result);
            canvas.Clear(background);

            using var avatar = helper.GetHeadAvatar(size - padding * 2, includeHat);
            canvas.DrawBitmap(avatar, padding, padding);

            return result;
        }

        /// <summary>生成圆角矩形头像</summary>
        public static SKBitmap GetRoundedAvatar(SkinHelper helper,
            int size = 128, float cornerRadius = 16f, bool includeHat = true)
        {
            using var square = helper.GetHeadAvatar(size, includeHat);

            var result = new SKBitmap(size, size, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(result);
            canvas.Clear(SKColors.Transparent);

            using var path = new SKPath();
            path.AddRoundRect(new SKRect(0, 0, size, size), cornerRadius, cornerRadius);
            canvas.ClipPath(path, antialias: true);
            canvas.DrawBitmap(square, 0, 0);

            return result;
        }

        /// <summary>获取皮肤所有区域的网格预览图</summary>
        public static SKBitmap GetSkinAtlas(SkinHelper helper, int scale = 4)
        {
            // 复制原始皮肤，放大显示
            int w = helper.SkinWidth  * scale;
            int h = helper.SkinHeight * scale;

            // 我们需要访问原始皮肤，这里简单从各部分拼合
            var parts = new (SkinPart part, int col, int row)[]
            {
                (SkinPart.HeadFront,    0, 0), (SkinPart.HeadBack,     1, 0),
                (SkinPart.HeadLeft,     2, 0), (SkinPart.HeadRight,    3, 0),
                (SkinPart.HatFront,     4, 0), (SkinPart.HatBack,      5, 0),
                (SkinPart.BodyFront,    0, 1), (SkinPart.BodyBack,     1, 1),
                (SkinPart.BodyLeft,     2, 1), (SkinPart.BodyRight,    3, 1),
                (SkinPart.LeftArmFront, 0, 2), (SkinPart.LeftArmBack,  1, 2),
                (SkinPart.RightArmFront,2, 2), (SkinPart.RightArmBack, 3, 2),
                (SkinPart.LeftLegFront, 0, 3), (SkinPart.LeftLegBack,  1, 3),
                (SkinPart.RightLegFront,2, 3), (SkinPart.RightLegBack, 3, 3),
            };

            int cellSize = 16 * scale;
            int cols = 6, rows = 4;
            var atlas = new SKBitmap(cols * cellSize, rows * cellSize);
            using var canvas = new SKCanvas(atlas);
            canvas.Clear(new SKColor(32, 32, 32));

            using var gridPaint = new SKPaint
            {
                Color       = new SKColor(64, 64, 64),
                StrokeWidth = 1,
                IsStroke    = true
            };

            foreach (var (part, col, row) in parts)
            {
                using var partBmp = helper.GetPartRaw(part);
                var dst = new SKRect(col * cellSize, row * cellSize,
                                     (col + 1) * cellSize, (row + 1) * cellSize);
                canvas.DrawBitmap(partBmp, dst, new SKPaint { FilterQuality = SKFilterQuality.None });

                // 绘制标签
                using var labelPaint = new SKPaint
                {
                    Color       = SKColors.White,
                    TextSize    = scale * 2,
                    IsAntialias = true
                };
                canvas.DrawText(part.ToString(), dst.Left + 2, dst.Bottom - 2, labelPaint);
                canvas.DrawRect(dst, gridPaint);
            }

            return atlas;
        }

        /// <summary>像素放大（最近邻，保持像素风格）</summary>
        public static SKBitmap PixelScale(SKBitmap source, int scale)
        {
            int w = source.Width  * scale;
            int h = source.Height * scale;
            var result = new SKBitmap(w, h, source.ColorType, source.AlphaType);
            using var canvas = new SKCanvas(result);
            canvas.DrawBitmap(source, new SKRect(0, 0, source.Width, source.Height),
                                      new SKRect(0, 0, w, h),
                new SKPaint { FilterQuality = SKFilterQuality.None });
            return result;
        }
    }
}
