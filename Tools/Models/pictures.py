# Side views of the guns for the choice screen: blender -b -P pictures.py -- <this folder> <output folder> [rifle|pistol]
import sys; A=sys.argv[sys.argv.index('--')+1:]; sys.path.insert(0,A[0])
from lib import *
import gun
for name,make,mid,size in(('Rifle',gun.rifle,(0,.03,-.02),.98),('Pistol',gun.pistol,(0,.01,-.05),.44)):
    if len(A)>2 and A[2]!=name.lower(): continue
    s=reset(); make(gun.mats()); s.world.node_tree.nodes['Background'].inputs[0].default_value=(.5,.56,.64,1); s.world.node_tree.nodes['Background'].inputs[1].default_value=.7
    cam((-1.5,mid[1]-.55,mid[2]+.38),mid,ortho=size)
    area((-1.2,-.4,1.4),(0,0,0),.9,32); area((-1.3,1.2,.2),(0,0,0),.6,14,(.75,.9,1)); area((.6,-1.2,.8),(0,0,0),.5,16)
    s.view_settings.view_transform='Standard'
    shot(f'{A[1]}/Gun_{name}_Side.png',1200,560,64,True)
