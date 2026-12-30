import sys; sys.path.insert(0,sys.argv[-2]); OUT=sys.argv[-1]
import lib
_f=lib.finish
def fin(o,m,bev=0,seg=3,smooth=True,parent=None): return _f(o,m,bev if bev>.0009 else 0,min(seg,2),smooth,parent)
lib.finish=fin
_c=lib.cyl
def cy(name,c,r,l,m,axis='Y',bev=.001,n=48,parent=None,r2=None): return _c(name,c,r,l,m,axis,bev if r>.008 else 0,(20 if r>.008 else 10) if r<.05 else 40,parent,r2)
lib.cyl=cy
_t=lib.tube
def tu(*a,**k):
    o=_t(*a,**k); o.data.bevel_resolution=1; o.data.resolution_u=5; return o
lib.tube=tu
import gun
from lib import *
def bake(objs,name):
    dg=bpy.context.evaluated_depsgraph_get(); new=[]
    R=Matrix.Rotation(math.pi,4,'Z')
    for o in objs:
        if o.hide_render: continue
        me=D.meshes.new_from_object(o.evaluated_get(dg),preserve_all_data_layers=True,depsgraph=dg)
        for i,mm in enumerate(me.materials):
            if mm is None: me.materials[i]=next(x for x in me.materials if x)
        n=D.objects.new('tmp',me); n.matrix_world=R@o.matrix_world; s.collection.objects.link(n); new.append(n)
    bpy.context.view_layer.update(); bpy.ops.object.select_all(action='DESELECT')
    for n in new: n.select_set(True)
    bpy.context.view_layer.objects.active=new[0]
    bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    if len(new)>1: bpy.ops.object.join()
    o=bpy.context.view_layer.objects.active; o.name=name; o.data.name=name
    o.data.calc_loop_triangles(); print('TRIS',name,len(o.data.loop_triangles),[m.name for m in o.data.materials]); return o
def save(objs,path):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=path,use_selection=True,object_types={'MESH'},apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_space_transform=True,mesh_smooth_type='OFF',add_leaf_bones=False,bake_anim=False,path_mode='STRIP')
s=reset(); g=gun.rifle(gun.mats()); bpy.context.view_layer.update()
def parts(g,groups):
    # groups: part name -> the pieces that move with it. Everything else is the Body.
    kids=list(g.children); base=lambda o:o.name.split('.')[0]; moving=[n for names in groups.values() for n in names]
    return [bake([o for o in kids if base(o) not in moving],'Body')]+[bake([o for o in kids if base(o) in names],part) for part,names in groups.items()]
save(parts(g,dict(Magazine=('mag','magw','mr'),Slide=('boltc','boltr','boltg','bolth'))),OUT+'/Gun_Rifle.fbx')
s=reset(); g=gun.pistol(gun.mats()); bpy.context.view_layer.update()
prof('pmag',[(-.080,-.06),(-.110,-.126),(-.064,-.126),(-.044,-.06)],.020,D.materials['metal'],.002,parent=g); prof('pmagw',[(-.074,-.07),(-.094,-.118),(-.084,-.118),(-.066,-.07)],.0206,D.materials['glow'],0,parent=g); bpy.context.view_layer.update()
save(parts(g,dict(Magazine=('base','pmag','pmagw'),Slide=('slide','gr','splate','fs','fsg','rsb','rs','rsg','topl'))),OUT+'/Gun_Pistol.fbx')
s=reset(); om=mat('enemy_glow',(1,.23,.02),0,.4,5); sl=mat('enemy_dark',(.03,.02,.018),.7,.3)
core=[box('tslab',(0,0,0),(.30,.022,.155),sl,.018,seg=2),tube('ti',[(px,-.014,pz) for px,pz in((-.125,-.062),(.125,-.062),(.125,.062),(-.125,.062))],.003,om,None,True,True),cyl('tc',(0,-.014,0),.022,.006,om)]
ring=[tube('tr',[(r*math.cos(i/64*6.2832),0,r*math.sin(i/64*6.2832)) for i in range(64)],w,om,None,True,True) for r,w in((.235,.0065),(.27,.0025))]
for k in range(4):
    t=math.pi/4+k*math.pi/2; ring.append(box('tk',(.252*math.cos(t),0,.252*math.sin(t)),(.07,.016,.018),om,.003,rot=(0,-t,0)))
bpy.context.view_layer.update(); c=bake(core,'Core'); r=bake(ring,'Ring'); save([c,r],OUT+'/PracticeTarget.fbx')
