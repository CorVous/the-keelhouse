#ifndef NIGHTJAR_DECK_GRAIN
#define NIGHTJAR_DECK_GRAIN
// The x coordinate runs along the fibres, y counts boards. World orientation
// is deliberately absent. The last component identifies an authored UV set.
// 41 = separate plank, 42 = continuous walking strip, 43 = fascia.
half3 DeckGrain(sampler2D surface, float4 q, float acrossBoard=-128.0) {
    float board=floor(q.y);
    float across=frac(q.y);
    float3 key=frac((board+17.53)*float3(.37821,.73214,.46258));
    key=frac((key+dot(key,key.yzx+29.3))*key.zxy);
    float2 axis=float2(q.x*.382,q.y*.186);
    float2 uv=axis+key.xy;
    float2 dx=ddx(axis),dy=ddy(axis);
    float acrossWidth=fwidth(q.y);
    // For high board numbers interpolate a second coordinate modulo 64.
    // Retain the original gradients for continuous strips and at a wrap.
    float origin=round((q.y-acrossBoard)/64)*64;
    float2 fineSlope=float2(ddx(acrossBoard),ddy(acrossBoard));
    if(q.y>=1024 && acrossBoard>=0 && abs(q.w-42)>.45 && abs(q.y-origin-acrossBoard)<.008){
        // Mirrored oak repeats every two tiles. Keep the board hash above.
        across=frac(acrossBoard);
        uv.y=acrossBoard*.186+2*frac(origin*.093)+key.y;
        dx.y=fineSlope.x*.186;
        dy.y=fineSlope.y*.186;
        acrossWidth=abs(fineSlope.x)+abs(fineSlope.y);
    }
    float footprint=max(length(dx),length(dy));
    float close=1-smoothstep(.023,.082,footprint);
    half3 oak=tex2Dgrad(surface,uv,dx,dy).rgb;
    float wear=1-smoothstep(.015,.38,min(q.x,q.z-q.x));
    float side=min(across,1-across);
    float aa=clamp(acrossWidth*.54,.002,.18);
    float gap=1-smoothstep(.005-aa,.016+aa,side);
    float bevel=smoothstep(.012,.023,side)*(1-smoothstep(.023,.046,side));
    float value=1+(.21*(key.z-.5)-.13*wear)*close;
    if(q.w<42.5){
        value*=1-(.70*gap-.14*bevel)*close;
        // Two recessed heads over each outside stringer.
        float2 delta=float2(min(q.x,q.z-q.x)-.162,(abs(across-.5)-.255)*.258);
        float radius=length(delta);
        float pixel=clamp(fwidth(q.x)+acrossWidth*.258,.0008,.018);
        float recess=1-smoothstep(.011-pixel*.5,.016+pixel*.5,radius);
        float glint=1-smoothstep(.004,.010,length(delta+float2(.002,.003)));
        value*=1+(-.75*recess+.44*glint)*(1-smoothstep(.007,.018,pixel));
    }
    return oak*value;
}
#endif
