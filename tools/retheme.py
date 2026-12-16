"""Re-colour the Uplink UI onto the Interstellar Reference palette (teal, orange and neutral; see docs/BRAND-ASSETS.md)."""
import re, sys, glob, colorsys, json
EXACT = {  # old RGB -> palette colour
 '7FE3FF':'5CE1E6','5FD0E0':'5CE1E6','7FE3A0':'5CE1E6',
 'CFE9F5':'E6E4DE','EAF6FB':'FAF7EE','E9F6FB':'FAF7EE','DCF3FB':'FAF7EE','EAFAFF':'FAF7EE',
 'FFB24D':'FF7700','FFD666':'FF914D','FFC978':'FF914D',
 '3D9BE0':'03B4C9','1177CC':'03B4C9','48A0C4':'03B4C9','4FA8CC':'03B4C9','2F7A99':'03B4C9',
}
def remap(rgb):
    rgb=rgb.upper()
    if rgb in EXACT: return EXACT[rgb]
    r,g,b=(int(rgb[i:i+2],16)/255 for i in (0,2,4))
    h,l,s=colorsys.rgb_to_hls(r,g,b); hd=h*360
    if s<0.08 or (r==g==b): return rgb
    if 170<=hd<=228:                      # the app's blue/cyan family
        if l>=0.6 and s<0.8: h2,s2=45,0.11          # light text -> warm neutral
        elif 0.35<=l<0.6 and s<0.4: h2,s2=45,0.07   # dim text -> warm grey
        elif l<0.3: h2,s2=189,s                     # dark surfaces -> dark teal
        else: h2,s2=187,max(s,0.6)                  # lines, selection -> teal
    elif 20<=hd<=58: h2,s2=26,s                     # ambers/golds -> orange
    else: return rgb                                # greens, reds: status colours stay
    r,g,b=colorsys.hls_to_rgb(h2/360,l,s2)
    return '%02X%02X%02X'%(round(r*255),round(g*255),round(b*255))
changes={}
def sub_uint(m):
    v=int(m.group(1)); a=v>>24; rgb='%06X'%(v&0xFFFFFF); n=remap(rgb)
    if n!=rgb: changes[rgb]=n
    return f'{m.group(0)[:m.start(1)-m.start(0)]}{(a<<24)|int(n,16)}u)'
def sub_hex(m):
    pre,a,rgb=m.group(1),m.group(2) or '',m.group(3); n=remap(rgb)
    if n.upper()!=rgb.upper(): changes[rgb.upper()]=n
    out=n if rgb.isupper() else n.lower()
    return pre+a+out
for f in sys.argv[1:]:
    s=open(f,encoding='utf-8').read(); o=s
    s=re.sub(r'(?:ImmutableSolidColorBrush|Color\.FromUInt32)\((\d+)u\)',sub_uint,s)
    s=re.sub(r'(#)([0-9A-Fa-f]{2}(?=[0-9A-Fa-f]{6}\b))?([0-9A-Fa-f]{6})\b',sub_hex,s)
    if s!=o: open(f,'w',encoding='utf-8').write(s)
print(json.dumps(changes,indent=0))
