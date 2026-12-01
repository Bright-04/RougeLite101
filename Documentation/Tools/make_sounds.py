"""Makes all sounds and music of the game. Everything is calculated here, so there is no foreign licence.

Needs numpy. Run it from the root of the repository: python Documentation/Tools/make_sounds.py
"""
import os
import wave

import numpy as np

R = 44100
OUT = 'Assets/Audio'
rng = np.random.default_rng(7)
def t(s): return np.arange(int(R*s))/R
def noise(s): return rng.uniform(-1,1,int(R*s))
def band(x,lo,hi,soft=0.35):
    X=np.fft.rfft(x); f=np.fft.rfftfreq(len(x),1/R)+1e-6
    g=1/(1+(lo/f)**(2/soft))/(1+(f/hi)**(2/soft)); return np.fft.irfft(X*g,len(x))
def sweep(a,b,s,curve=3.0):
    x=t(s)/s; f=b+(a-b)*np.exp(-curve*x); return 2*np.pi*np.cumsum(f)/R
def tri(p): return 2/np.pi*np.arcsin(np.sin(p))
def sq(p,k=4): return np.tanh(k*np.sin(p))
def env(n,a=.004,d=.15,hold=0.):
    x=np.arange(n)/R; e=np.minimum(1,x/a)*np.where(x<a+hold,1,np.exp(-(x-a-hold)/d)); fade=min(n,int(.008*R)); e[-fade:]*=np.linspace(1,0,fade); return e
def mix(*parts):
    n=max(int(R*o)+len(x) for o,x in parts); y=np.zeros(n)
    for o,x in parts: i=int(R*o); y[i:i+len(x)]+=x
    return y
def E(x,a=.004,d=.15,hold=0.): return x*env(len(x),a,d,hold)
def pluck(f,s,bright=.5):
    P=max(2,int(round(R/f))); n=int(R*s); y=np.zeros(n+P+1); b=rng.uniform(-1,1,P); b=np.convolve(np.r_[b,b],np.ones(max(1,int(6*(1-bright))+1))/max(1,int(6*(1-bright))+1),'same')[:P]; y[1:P+1]=b-b.mean()
    i=P+1
    while i<n+P+1:
        j=min(i+P-1,n+P+1); y[i:j]=.4985*(y[i-P:j-P]+y[i-P-1:j-P-1]); i=j
    return E(y[1:n+1],.002,s*.45)
def bell(f,s,d=.3): x=t(s); return E(np.sin(2*np.pi*f*x)+.45*np.sin(2*np.pi*f*2.01*x)*np.exp(-x*9)+.2*np.sin(2*np.pi*f*3.98*x)*np.exp(-x*16),.003,d)
def save(name,x,peak=.7):
    x=np.asarray(x,float); m=np.abs(x).max(); x=np.tanh(x/m*1.15)/np.tanh(1.15)*peak
    path=os.path.join(OUT,name+'.wav'); os.makedirs(os.path.dirname(path),exist_ok=True)
    with wave.open(path,'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(R); w.writeframes((x*32767).astype('<i2').tobytes())
def whoosh(s,lo,hi,peak=.4):
    n=noise(s); x=np.linspace(0,1,len(n)); a=band(n,lo,hi*.5); b=band(n,lo*2,hi); w=np.exp(-((x-peak)/.2)**2); return (a*(1-x)+b*x)*w
N={n:i for i,n in enumerate(['C','C#','D','D#','E','F','F#','G','G#','A','A#','B'])}
def hz(n): return 440*2**((N[n[:-1]]+12*(int(n[-1])+1)-69)/12)
def sfx():
    save('Effects/MeleeSwing',whoosh(.22,500,5000),.45)
    save('Effects/BowShot',mix((0,E(tri(sweep(420,150,.12)),.001,.04)*.8),(.01,whoosh(.2,1200,7000,.2)*.8)),.5)
    save('Effects/StaffShot',mix((0,E(tri(sweep(330,720,.25,2)),.02,.09)),(.02,E(band(noise(.25),2000,7000),.03,.07)*.5)),.45)
    save('Effects/Hit',mix((0,E(tri(sweep(230,70,.14,5)),.001,.045)),(0,E(band(noise(.09),500,4500),.001,.02)*1.1)),.6)
    save('Effects/CriticalHit',mix((0,E(tri(sweep(300,55,.28,5)),.001,.08)),(0,E(band(noise(.16),400,7000),.001,.04)*1.2),(.02,bell(1570,.25,.07)*.35)),.75)
    save('Effects/EnemyDeath',mix((0,E(sq(sweep(320,60,.35,3),2),.003,.11)*.6),(.05,E(band(noise(.35),200,2200),.01,.1)*1.1)),.6)
    save('Effects/PlayerHurt',mix((0,E(sq(sweep(210,95,.25,4),2),.002,.08)*.8),(0,E(band(noise(.12),200,1800),.001,.035))),.7)
    save('Effects/Dash',whoosh(.28,250,2600,.3),.5)
    save('Effects/Fireball',mix((0,whoosh(.45,150,2200,.25)*1.4),(0,E(tri(sweep(190,70,.35,3)),.01,.12)*.7)),.6)
    c=noise(.7); crack=E(band(c,900,9000),.001,.05)+.8*E(band(noise(.7),50,500),.004,.22)
    for o in (.04,.09,.15): crack[int(o*R):]+=.5*E(band(noise(.7-o),1500,9000),.001,.02)[:len(crack)-int(o*R)]
    save('Effects/Lightning',crack,.75)
    save('Effects/FrostNova',mix((0,whoosh(.5,900,6500,.2)*.8),*[(.03*i,bell(f,.6,.16)*.35) for i,f in enumerate((1318,1568,1976,2349,2637))]),.55)
    save('Effects/PickUp',mix((0,bell(880,.15,.05)),(.06,bell(1318,.25,.08))),.4)
    save('Effects/Gold',mix((0,bell(1976,.12,.035)),(.05,bell(2637,.22,.06))),.32)
    save('Effects/ChestOpen',mix((0,E(band(noise(.1),150,900),.002,.03)*1.3),(.05,E(tri(sweep(110,170,.25,1)),.03,.09)*.4),*[(.22+.07*i,bell(hz(n),.5,.16)*.6) for i,n in enumerate(('G4','C5','E5','G5'))]),.55)
    save('Effects/GateClose',mix((0,E(band(noise(.4),80,700),.05,.12)*.8),(.28,E(tri(sweep(120,45,.35,5)),.001,.1)*1.3),(.28,E(band(noise(.15),200,2500),.001,.03))),.65)
    save('Effects/LevelUp',mix(*[(.09*i,bell(hz(n),.7,.22)) for i,n in enumerate(('C5','E5','G5','C6'))],(.36,bell(hz('E6'),.8,.25)*.5)),.5)
    save('Effects/Button',mix((0,E(tri(sweep(620,430,.05,3)),.001,.015))),.3)
    save('Effects/Trade',mix((0,E(band(noise(.05),800,4000),.001,.012)*.6),(.03,bell(1318,.2,.06)),(.1,bell(1760,.35,.1))),.4)
    save('Effects/BossSlam',mix((0,E(tri(sweep(110,32,.8,5)),.001,.25)*1.4),(0,E(band(noise(.6),60,1400),.002,.13)*1.2)),.85)
    save('Effects/Win',mix(*[(o,bell(hz(n),1.2,.35)*.7+0) for o,n in ((0,'G4'),(.14,'C5'),(.28,'E5'),(.42,'G5'),(.42,'E5'),(.75,'A5'),(.75,'C5'),(1.05,'C6'),(1.05,'G5'),(1.05,'E5'))]),.55)
    save('Effects/Lose',mix(*[(o,pluck(hz(n),1.8,.3)) for o,n in ((0,'E4'),(.3,'D4'),(.6,'C4'),(1.0,'A3'),(1.0,'E3'),(1.0,'C4'))]),.55)
    save('Effects/GunShot',mix((0,E(band(noise(.22),300,6000),.0008,.035)*1.4),(0,E(tri(sweep(260,60,.16,6)),.001,.04))),.6)
    save('Effects/EnemyArrow',mix((0,E(tri(sweep(300,110,.12)),.001,.04)*.8),(.01,whoosh(.18,700,4200,.2)*.7)),.4)
    save('Effects/EnemyFire',mix((0,whoosh(.3,250,2600,.2)*1.2),(0,E(tri(sweep(300,120,.22,3)),.01,.07)*.6)),.45)
    save('Effects/SlimeSpit',mix((0,E(np.sin(sweep(180,520,.14,2)),.01,.04)),(.02,E(band(noise(.1),300,1500),.004,.025)*.6)),.45)
    save('Effects/BossSlash',mix((0,whoosh(.4,180,3200,.3)*1.4),(.05,E(tri(sweep(160,60,.3,3)),.02,.09)*.6)),.7)
    save('Effects/GateOpen',mix((0,E(tri(sweep(60,110,.2,2)),.01,.06)*.8),(.05,E(band(noise(.4),80,800),.05,.12)*.8)),.5)
    save('Effects/Blessing',mix(*[(.12*i,bell(hz(n),1.2,.4)*.6) for i,n in enumerate(('D5','A5','D6','F#6'))]),.45)
class Loop:
    """A piece whose tail runs over into its own beginning, so it repeats without a gap."""
    def __init__(s,bpm,bars): s.b=60/bpm; s.n=int(R*s.b*4*bars); s.y=np.zeros(s.n)
    def add(s,beat,x,g=1.):
        i=int(beat*s.b*R)%s.n
        while len(x): k=min(len(x),s.n-i); s.y[i:i+k]+=g*x[:k]; x=x[k:]; i=0
def pad(f,s,d=1.004):
    x=t(s); v=sum(np.sin(2*np.pi*f*k*m*x+p)/k**1.8 for k in (1,2,3) for m,p in ((1,0),(d,1.3),(1/d,2.1))); a=int(.35*len(x)); e=np.ones(len(x)); e[:a]=np.sin(np.linspace(0,np.pi/2,a))**2; e[-a:]=np.cos(np.linspace(0,np.pi/2,a))**2; return v*e/3
def music():
    m=Loop(88,8); ch=[('D3','F#3','A3'),('B2','D3','F#3'),('G2','B2','D3'),('A2','C#3','E3')]*2
    tune=[(0,'F#5'),(1.5,'E5'),(2,'D5'),(4,'B4'),(6,'D5'),(8,'E5'),(9.5,'D5'),(10,'B4'),(12,'A4'),(14,'C#5'),(16,'D5'),(17.5,'F#5'),(18,'A5'),(20,'F#5'),(22,'D5'),(24,'E5'),(25,'D5'),(26,'B4'),(28,'C#5'),(30,'A4')]
    for i,c in enumerate(ch):
        for n in c: m.add(i*4-.4,pad(hz(n),4.8*m.b),.16)
        up=[c[0],c[1],c[2],c[1]]
        for k in range(8): n=up[k%4]; m.add(i*4+k*.5,pluck(hz(n[:-1]+str(int(n[-1])+1)),1.4,.35),.20 if k%2 else .28)
        m.add(i*4,pluck(hz(c[0]),2.2,.15),.5)
    for b,n in tune: m.add(b,pluck(hz(n),1.8,.55),.42); m.add(b+.75,pluck(hz(n),1.4,.3),.10)
    save('Music/Forest',m.y,.45)
    m=Loop(66,8); ch=[('A2','C3','E3'),('F2','A2','C3'),('D2','F2','A2'),('E2','G#2','B2')]*2
    tune=[(0,'E4'),(3,'C4'),(4,'A3'),(8,'F4'),(11,'E4'),(12,'D4'),(14,'B3'),(16,'C4'),(18,'E4'),(20,'A4'),(24,'F4'),(26,'D4'),(28,'E4'),(30,'G#4')]
    for i,c in enumerate(ch):
        for n in c: m.add(i*4-.5,pad(hz(n),5*m.b,1.007),.12); m.add(i*4-.5,pad(hz(n)*2,5*m.b,1.006),.15)
        m.add(i*4,E(np.sin(sweep(70,46,1.4,4)),.004,.4),.3); m.add(i*4+2.5,E(np.sin(sweep(62,44,1.,4)),.004,.25),.14)
    for b,n in tune: m.add(b,bell(hz(n),2.6,.9),.2); m.add(b+1,bell(hz(n),2.,.7),.05)
    w=band(noise(m.n/R),120,500); m.y+=w*.05*(1+np.sin(2*np.pi*np.arange(m.n)/m.n*2))
    save('Music/DarkFantasy',m.y,.45)
    m=Loop(132,8); roots=['A2','A2','F2','G2','A2','A2','F2','E2']
    tune=[(0,'A4'),(1.5,'C5'),(3,'B4'),(4,'E5'),(6,'D5'),(8,'C5'),(9.5,'A4'),(11,'C5'),(12,'B4'),(14,'G4'),(16,'A4'),(17.5,'C5'),(19,'E5'),(20,'A5'),(22,'G5'),(24,'F5'),(25.5,'E5'),(27,'C5'),(28,'B4'),(30,'G#4')]
    for i,r in enumerate(roots):
        f=hz(r)
        for k in range(8): m.add(i*4+k*.5,E(sq(2*np.pi*f*t(.2),1.6),.003,.09),.30 if k%2==0 else .2)
        for n in (f*2,f*3): m.add(i*4-.15,pad(n,4.3*m.b),.12)
        for k in (0,1,2,3): m.add(i*4+k,E(np.sin(sweep(130,45,.3,7)),.001,.09),.62)
        for k in (1,3): m.add(i*4+k,E(band(noise(.18),900,5500),.001,.045),.6)
        for k in range(8): m.add(i*4+k*.5,E(band(noise(.05),5000,11000),.001,.012),.22)
    for b,n in tune: m.add(b,E(sq(2*np.pi*hz(n)*t(.55),1.2),.008,.2),.2); m.add(b+.75,E(tri(2*np.pi*hz(n)*t(.4)),.008,.14),.07)
    save('Music/Boss',m.y,.5)


if __name__ == '__main__':
    sfx()
    music()
