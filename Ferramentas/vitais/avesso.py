# avesso.py arq.fbx ...: pedacos com as faces viradas para dentro (o Unity nao desenha o avesso)
import bpy,sys,numpy as np
for arq in sys.argv[1:]:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=arq); ruins=0; tot=0
    for o in bpy.data.objects:
        if o.type!='MESH': continue
        me=o.data; me.calc_loop_triangles(); co=np.array([v.co for v in me.vertices]); t=np.array([x.vertices for x in me.loop_triangles]); mat=np.array([x.material_index for x in me.loop_triangles])
        from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
        _,pos=np.unique(co.round(5),axis=0,return_inverse=True); pos=pos.ravel(); T=pos[t]; n=pos.max()+1; g=coo_matrix((np.ones(len(T)*2),(np.r_[T[:,0],T[:,1]],np.r_[T[:,1],T[:,2]])),shape=(n,n)); k=connected_components(g,directed=False)[1][T[:,0]]
        c=co[t].mean((1,))*0+0; vol=np.einsum('ij,ij->i',co[t[:,0]]-co.mean(0),np.cross(co[t[:,1]]-co.mean(0),co[t[:,2]]-co.mean(0)))/6
        for q in np.unique(k):
            s=vol[k==q].sum(); tot+=1
            if s<-1e-9: ruins+=1; print('   avesso',o.name,me.materials[mat[k==q][0]].name,(k==q).sum(),'faces')
    print(arq.split('/')[-1],'pedacos',tot,'do avesso',ruins)
