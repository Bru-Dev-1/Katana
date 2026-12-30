#version 130

uniform sampler2D atlas;   // r = glifo, g = halo
uniform vec2 res;
uniform float t;
uniform vec3 color;
uniform float densidad;

out vec4 salida;

float azar(vec2 p)
{
    vec3 q = fract(vec3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}

void main()
{
    float alto = floor(res.y / 48.0);
    vec2 celda = vec2(floor(alto * 0.8), alto);
    vec2 px = vec2(gl_FragCoord.x, res.y - gl_FragCoord.y);
    vec2 c = floor(px / celda);
    vec2 uv = fract(px / celda);

    // d = filas que lleva la cabeza de ventaja sobre esta celda
    float largo = mix(35.0, 75.0, azar(vec2(c.x, 1.0)));
    float vel = mix(7.0, 20.0, azar(vec2(c.x, 2.0)));
    float p = t * vel + azar(vec2(c.x, 3.0)) * 500.0 + 100.0 - c.y;
    float gota = floor(p / largo);
    float d = floor(mod(p, largo));
    float estela = largo * mix(0.35, 0.95, azar(vec2(c.x + 50.0, gota)));

    float b = 0.0;
    if (azar(vec2(c.x, gota + 7.0)) < densidad)
        b = pow(clamp(1.0 - d / estela, 0.0, 1.0), 1.1);
    if (b <= 0.0) { salida = vec4(0.0, 0.0, 0.0, 1.0); return; }
    float cabeza = d < 1.0 ? 1.0 : 0.0;
    b *= mix(0.55, 1.0, azar(c + 11.0));

    // cada celda cambia de letra a su ritmo
    float f = azar(c + 23.0);
    float cambio = floor(t * mix(0.1, 1.8, f * f) + f * 10.0);
    float n = floor(azar(c + vec2(cambio * 3.0, cambio * 5.0)) * 64.0);
    vec2 pos = (vec2(mod(n, 8.0), floor(n / 8.0)) + uv) / 8.0;
    vec2 g = textureLod(atlas, pos, log2(64.0 / alto)).rg;

    vec3 base = color;
    if (color == vec3(0.0))
    {
        float tono = px.x / res.x + c.y * 0.006 - t * 0.04;
        base = mix(vec3(1.0), clamp(abs(fract(tono + vec3(0.0, 2.0, 1.0) / 3.0) * 6.0 - 3.0) - 1.0, 0.0, 1.0), 0.85);
    }
    vec3 tinta = color == vec3(0.0) ? base : mix(base, vec3(0.88, 1.0, 0.92), cabeza);
    vec3 rgb = tinta * g.r * max(b, cabeza);
    rgb += base * g.g * (b * 0.3 + cabeza * 0.7);
    salida = vec4(rgb, 1.0);
}
