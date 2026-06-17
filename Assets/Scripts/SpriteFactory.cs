using UnityEngine;

// Генерируем все спрайты кодом, чтобы не подключать картинки.
// Стараемся сделать покрасивее: объём, кратеры, градиенты, звёздное небо.
public static class SpriteFactory
{
    // ---------- Метеорит: каменюка с объёмом и кратерами ----------
    public static Sprite CreateMeteor(int size, int seed)
    {
        Random.State old = Random.state;
        Random.InitState(seed);

        Texture2D tex = NewTexture(size);
        float r = size / 2f - 1f;
        Vector2 c = new Vector2(size / 2f, size / 2f);

        // направление света (сверху-слева)
        Vector3 light = new Vector3(-0.5f, 0.6f, 0.65f).normalized;
        Color baseCol = new Color(0.46f, 0.41f, 0.37f);

        // заранее накидываем несколько кратеров
        int craterCount = Random.Range(3, 6);
        Vector2[] craterPos = new Vector2[craterCount];
        float[] craterR = new float[craterCount];
        for (int i = 0; i < craterCount; i++)
        {
            float a = Random.value * Mathf.PI * 2f;
            float dd = Random.Range(0f, r * 0.6f);
            craterPos[i] = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * dd;
            craterR[i] = Random.Range(r * 0.12f, r * 0.28f);
        }

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - c.x) / r;
                float dy = (y - c.y) / r;
                float d2 = dx * dx + dy * dy;
                if (d2 > 1f) { tex.SetPixel(x, y, Color.clear); continue; }

                // нормаль сферы -> объёмное освещение
                float dz = Mathf.Sqrt(Mathf.Max(0f, 1f - d2));
                Vector3 normal = new Vector3(dx, dy, dz);
                float lit = Mathf.Clamp01(Vector3.Dot(normal, light));
                float shade = 0.35f + 0.75f * lit;

                // шумок для шероховатости
                float n = Mathf.PerlinNoise(x * 0.12f, y * 0.12f);
                shade *= 0.85f + 0.3f * n;

                // кратеры: темнее в центре, чуть светлее по краю
                for (int i = 0; i < craterCount; i++)
                {
                    float cd = Vector2.Distance(new Vector2(x, y), craterPos[i]);
                    if (cd < craterR[i])
                    {
                        float k = cd / craterR[i];
                        shade *= Mathf.Lerp(0.55f, 1.05f, k); // дно тёмное, кромка светлее
                    }
                }

                Color col = baseCol * shade;
                // мягкий тёмный контур по краю
                float edge = Mathf.Clamp01((1f - Mathf.Sqrt(d2)) * r);
                col.a = Mathf.Clamp01(edge);
                tex.SetPixel(x, y, col);
            }
        }

        tex.Apply();
        Random.state = old;
        return ToSprite(tex);
    }

    // ---------- Корабль: с градиентом, кабиной и дюзой ----------
    public static Sprite CreateShip(int size)
    {
        Texture2D tex = NewTexture(size);
        int cx = size / 2;

        Color bodyTop = new Color(0.55f, 0.9f, 1f);   // светлый нос
        Color bodyBottom = new Color(0.15f, 0.45f, 0.85f); // тёмный низ
        Color outline = new Color(0.85f, 0.97f, 1f);
        Color cockpit = new Color(0.1f, 0.15f, 0.25f);
        Color flame = new Color(1f, 0.7f, 0.2f);

        for (int y = 0; y < size; y++)
        {
            float t = (float)y / size;                 // 0 низ ... 1 верх
            float halfWidth = (1f - t) * (size * 0.46f);
            for (int x = 0; x < size; x++)
            {
                float dxAbs = Mathf.Abs(x - cx);
                if (dxAbs > halfWidth) continue;        // вне корпуса

                Color col = Color.Lerp(bodyBottom, bodyTop, t);

                // контур
                if (dxAbs > halfWidth - 2f || y < 2)
                    col = outline;

                tex.SetPixel(x, y, col);
            }
        }

        // кабина
        Vector2 cockC = new Vector2(cx, size * 0.6f);
        float cockR = size * 0.12f;
        DrawCircle(tex, cockC, cockR, cockpit);

        // дюза снизу
        for (int y = 0; y < size * 0.1f; y++)
            for (int x = cx - (int)(size * 0.12f); x <= cx + (int)(size * 0.12f); x++)
                if (x >= 0 && x < size) tex.SetPixel(x, y, flame);

        tex.Apply();
        return ToSprite(tex);
    }

    // ---------- Звёздное небо на весь фон ----------
    public static Sprite CreateStarfield(int w, int h)
    {
        Texture2D tex = new Texture2D(w, h);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color top = new Color(0.02f, 0.02f, 0.06f);
        Color bottom = new Color(0.06f, 0.03f, 0.12f);

        for (int y = 0; y < h; y++)
        {
            float t = (float)y / h;
            Color baseCol = Color.Lerp(bottom, top, t);
            for (int x = 0; x < w; x++)
            {
                // лёгкая туманность
                float neb = Mathf.PerlinNoise(x * 0.02f, y * 0.02f);
                Color col = baseCol + new Color(0.05f, 0.0f, 0.08f) * (neb * neb);
                tex.SetPixel(x, y, col);
            }
        }

        // звёзды
        int stars = (int)(w * h * 0.01f);
        for (int i = 0; i < stars; i++)
        {
            int x = Random.Range(0, w);
            int y = Random.Range(0, h);
            float b = Random.Range(0.3f, 1f);
            Color star = new Color(b, b, b * Random.Range(0.9f, 1f));
            tex.SetPixel(x, y, star);

            // редкие крупные звёзды со свечением
            if (Random.value < 0.05f)
            {
                Color glow = star * 0.5f;
                if (x + 1 < w) tex.SetPixel(x + 1, y, glow);
                if (x - 1 >= 0) tex.SetPixel(x - 1, y, glow);
                if (y + 1 < h) tex.SetPixel(x, y + 1, glow);
                if (y - 1 >= 0) tex.SetPixel(x, y - 1, glow);
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
    }

    // ---------- helpers ----------
    private static Texture2D NewTexture(int size)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, Color.clear);
        return tex;
    }

    private static void DrawCircle(Texture2D tex, Vector2 center, float radius, Color color)
    {
        int x0 = Mathf.Max(0, (int)(center.x - radius));
        int x1 = Mathf.Min(tex.width - 1, (int)(center.x + radius));
        int y0 = Mathf.Max(0, (int)(center.y - radius));
        int y1 = Mathf.Min(tex.height - 1, (int)(center.y + radius));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
                if (Vector2.Distance(new Vector2(x, y), center) <= radius)
                    tex.SetPixel(x, y, color);
    }

    private static Sprite ToSprite(Texture2D tex)
    {
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f), tex.width);
    }

    // оставлено на всякий случай (простой кружок)
    public static Sprite CreateCircle(int size, Color color)
    {
        Texture2D tex = NewTexture(size);
        float r = size / 2f;
        Vector2 center = new Vector2(r, r);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float a = Mathf.Clamp01(r - Vector2.Distance(new Vector2(x, y), center));
                tex.SetPixel(x, y, new Color(color.r, color.g, color.b, color.a * a));
            }
        tex.Apply();
        return ToSprite(tex);
    }
}
