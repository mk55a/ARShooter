import bpy, math, random
from mathutils import Vector, Matrix
D=bpy.data
def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s=bpy.context.scene; s.render.engine='CYCLES'
    try:
        p=bpy.context.preferences.addons['cycles'].preferences
        for t in ('CUDA',):
            try:
                p.compute_device_type=t; p.get_devices()
                for d in p.devices: d.use=True
                s.cycles.device='GPU'; break
            except Exception as e: print(e)
    except Exception as e: print('gpu',e)
    s.cycles.use_denoising=True; s.cycles.denoiser='OPENIMAGEDENOISE'; s.cycles.max_bounces=6
    s.world=D.worlds.new('w'); s.world.use_nodes=True
    return s
def mat(name,col,metal=0,rough=.5,emit=0,alpha=1,bump=0):
    m=D.materials.new(name); m.use_nodes=True; nt=m.node_tree
    b=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED')
    b.inputs['Base Color'].default_value=(*col,1); b.inputs['Metallic'].default_value=metal; b.inputs['Roughness'].default_value=rough
    if emit: b.inputs['Emission Color'].default_value=(*col,1); b.inputs['Emission Strength'].default_value=emit
    if alpha<1: b.inputs['Alpha'].default_value=alpha
    if bump:
        n=nt.nodes.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=bump
        u=nt.nodes.new('ShaderNodeBump'); u.inputs['Strength'].default_value=.25; u.inputs['Distance'].default_value=.002
        nt.links.new(n.outputs[0],u.inputs['Height']); nt.links.new(u.outputs[0],b.inputs['Normal'])
    return m
def finish(o,m,bev=0,seg=3,smooth=True,parent=None):
    if m: o.data.materials.append(m)
    if bev:
        b=o.modifiers.new('b','BEVEL'); b.width=bev; b.segments=seg; b.limit_method='ANGLE'; b.angle_limit=math.radians(25)
        b.harden_normals=False
    if smooth:
        for p in o.data.polygons: p.use_smooth=True
        w=o.modifiers.new('wn','WEIGHTED_NORMAL'); w.keep_sharp=True
    if parent: o.parent=parent
    return o
def mesh(name,v,f):
    me=D.meshes.new(name); me.from_pydata(v,[],f); me.update()
    o=D.objects.new(name,me); bpy.context.scene.collection.objects.link(o)
    import bmesh; bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free()
    return o
def box(name,c,s,m,bev=.003,rot=(0,0,0),parent=None,seg=3):
    x,y,z=[a/2 for a in s]
    v=[(sx*x,sy*y,sz*z) for sx in(-1,1) for sy in(-1,1) for sz in(-1,1)]
    o=mesh(name,v,[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)])
    o.location=c; o.rotation_euler=rot
    return finish(o,m,bev,seg,parent=parent)
def prof(name,pts,w,m,bev=.003,x=0,parent=None,seg=3,taper=None):
    n=len(pts); a=[(x-w/2,p[0],p[1]) for p in pts]; b=[(x+w/2,p[0],p[1]) for p in pts]
    o=mesh(name,a+b,[tuple(range(n)),tuple(range(2*n-1,n-1,-1))]+[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)])
    return finish(o,m,bev,seg,parent=parent)
def cyl(name,c,r,l,m,axis='Y',bev=.001,n=48,parent=None,r2=None):
    r2=r if r2 is None else r2
    v=[];
    for k,(yy,rr) in enumerate(((-l/2,r),(l/2,r2))):
        for i in range(n):
            t=2*math.pi*i/n; a,b=rr*math.cos(t),rr*math.sin(t)
            v.append((a,yy,b) if axis=='Y' else ((yy,a,b) if axis=='X' else (a,b,yy)))
    f=[tuple(range(n)),tuple(range(2*n-1,n-1,-1))]+[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)]
    o=mesh(name,v,f); o.location=c
    return finish(o,m,bev,2,parent=parent)
def tube(name,pts,r,m,parent=None,cyclic=False,poly=False):
    c=D.curves.new(name,'CURVE'); c.dimensions='3D'; c.bevel_depth=r; c.bevel_resolution=4
    if poly:
        s=c.splines.new('POLY'); s.points.add(len(pts)-1)
        for p,q in zip(s.points,pts): p.co=(*q,1)
    else:
        s=c.splines.new('BEZIER'); s.bezier_points.add(len(pts)-1)
        for p,q in zip(s.bezier_points,pts): p.co=q; p.handle_left_type=p.handle_right_type='AUTO'
    s.use_cyclic_u=cyclic
    o=D.objects.new(name,c); bpy.context.scene.collection.objects.link(o); c.materials.append(m)
    if parent:o.parent=parent
    return o
def cut(o,cutter):
    b=o.modifiers.new('c','BOOLEAN'); b.object=cutter; b.operation='DIFFERENCE'; b.solver='EXACT'
    o.modifiers.move(len(o.modifiers)-1,0); cutter.hide_render=True; cutter.hide_viewport=True; cutter.display_type='WIRE'
def area(loc,to,size,power,col=(1,1,1)):
    l=D.lights.new('a','AREA'); l.size=size; l.energy=power; l.color=col
    o=D.objects.new('a',l); o.location=loc; o.rotation_euler=(Vector(to)-Vector(loc)).to_track_quat('-Z','Y').to_euler()
    bpy.context.scene.collection.objects.link(o); return o
def cam(loc,to,vfov=None,ortho=None):
    c=D.cameras.new('c'); o=D.objects.new('c',c); o.location=loc
    o.rotation_euler=(Vector(to)-Vector(loc)).to_track_quat('-Z','Y').to_euler(); c.clip_start=.005
    if ortho: c.type='ORTHO'; c.ortho_scale=ortho
    else: c.sensor_fit='VERTICAL'; c.angle_y=math.radians(vfov)
    bpy.context.scene.collection.objects.link(o); bpy.context.scene.camera=o; return o
def shot(path,w,h,samples=96,transparent=False):
    s=bpy.context.scene; s.render.resolution_x=w; s.render.resolution_y=h; s.cycles.samples=samples
    s.render.film_transparent=transparent; s.render.image_settings.file_format='PNG'
    s.render.image_settings.color_mode='RGBA' if transparent else 'RGB'; s.render.filepath=path
    bpy.ops.render.render(write_still=True)
