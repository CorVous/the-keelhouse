from pathlib import Path
base=Path('Assets/Nightjar')
s=(base/'Keelhouse.shader').read_text()
assert s.count('color=washed;')==1
s=s.replace('Nightjar/Keelhouse Clay','Nightjar/Keelhouse Rivetwork').replace('_Water("Water"','_Pier("Grown bearing",Float)=0\n  _Water("Water"').replace('float _Water;', 'float _Water, _Pier;')
s=s.replace('        color=washed;',"""        // Match the lift size to multiples of the original 3.66 x 1.83 formwork.
        float sidewall=1-smoothstep(.72,.95,a.y);
        float2 fw=max(fwidth(wall),.0001);
        float pixel=max(fw.x,fw.y);
        if(_Pier<.5){
           float2 pitch=float2(29.28,10.98);
           float2 uv0=wall/pitch;
           uv0.x+=.375*floor(uv0.y);
           float2 id=floor(uv0);
           float2 d=abs(frac(uv0)-.5)*pitch;
           float2 gap=.5*pitch-d;
           float seed=frac(dot(frac(id*float2(.37212,.79134)),float2(5.279,6.196)));
           float joint=JointKS(min(gap.x,gap.y),.107,pixel*.64);
           float bevel=JointKS(abs(gap.y-.226),.063,fw.y*.6);
           float tie=length(gap-float2(1.44,1.24));
           float head=JointKS(tie,.256,pixel*.6);
           float ring=JointKS(abs(tie-.32),.071,pixel*.6);
           float fillet=JointKS(max(gap.x-1.06,d.y-.37),.04,pixel*.65);
           float wear=1-smoothstep(.14,.92,pixel);
           float face=sidewall*(1-smoothstep(1.2,4.6,pixel));
           float weep=abs(gap.x-1.44+.12*(grain-.6));
           float tail=(1-smoothstep(.07,.44+stain,weep))*smoothstep(.24,.84,frac(uv0.y))*step(frac(uv0.y),.886);
           float wet=saturate((tail*.58+exp2(-gap.x*1.34)*.58)*(.36+2.1*stain+seed));
           washed*=lerp(1.,float3(.51,.72,.64),face*wet);
           washed*=1+face*((seed-.5)*.198+wear*(.3*bevel-.65*head+.24*ring-.47*joint));
           washed=lerp(washed,float3(.16,.076,.034)*(.68+open+grain),fillet*wear*face*step(.74,seed)*smoothstep(.06,.35,i.tint.r));
        }else{
           // Accretion ridges wrap around the shaft, independent of the face projection.
           float h=p.y+1.28*sin(.091*p.x+.048*p.z)+2.8*sin(.094*p.z-.062*p.x+.055*p.y);
           float phase=h+.54*sin(.68*h+.118*p.x)+.26*sin(.44*p.z-.23*p.x);
           float dx=max(.0001,fwidth(phase));
           float ledge=abs(frac(phase/6.8)-.5)*6.8;
           float seam=JointKS(ledge,.16,dx*.68);
           float rim=JointKS(abs(ledge-.35),.13,dx*.62);
           float layers=.067*cos(phase*6.47+.64*sin(phase*2.6))*(1-smoothstep(.04,.34,dx));
           float nacre=smoothstep(.21,.5,i.tint.g);
           float band=(1-smoothstep(.34,2.1,dx))*(rim*.142-seam*.247+layers);
           float patina=.5+.5*cos(.55*h+.041*p.z+.06*p.x+1.8*stain);
           washed*=1+nacre*(band+lerp(float3(-.15,-.035,.018),float3(.107,.046,-.055),patina));
           washed+=nacre*fresnel*float3(.022,.038,.033)*patina;
        }
        float shore=1-smoothstep(-2.,12.,p.y+1.5*grain+5*stain);
        washed*=lerp(1.,float3(.42,.67,.53),shore);
        color=washed;""")
(base/'Keelhouse/Swifts/Rivetwork.shader').write_bytes(s.encode())
