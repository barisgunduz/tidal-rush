using UnityEngine;
using UnityEngine.UI;

// A small cut-paper harbor drawn from the same palette as the map.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class HarborPrint : MaskableGraphic
{
    public int Region;
    public bool Echo, Channel;

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Color32 teal = new(79,209,197,255), paper = new(232,236,244,255);
        Color32 sea = new(30,42,69,255), dim = new(139,147,167,255);
        void Quad(Color32 ink, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            int n = mesh.currentVertCount;
            foreach (var p in new[] { a,b,c,d }) mesh.AddVert(p, ink, Vector2.zero);
            mesh.AddTriangle(n,n+1,n+2);
            mesh.AddTriangle(n,n+2,n+3);
        }
        void Bar(Color32 ink, float x, float y, float w, float h) =>
            Quad(ink,new(x,y),new(x,y+h),new(x+w,y+h),new(x+w,y));

        Bar(sea,-365,-95,730,190);
        for (int i = 0; i < 3; i++)
        {
            float x = -365 + i * 240;
            Quad(dim,new(x,-30),new(x+115,12+Region*16),new(x+250,-30),new(x,-30));
        }
        for (int i = 0; i < 4; i++)
            Bar(i == 0 ? teal : dim, -340 + 55*i, -40 - i*13, 680 - 110*i, 3);
        float ship = -160 + Region * 95;
        Quad(teal,new(ship-70,-10),new(ship+65,-10),new(ship+43,-37),new(ship-45,-37));
        Quad(paper,new(ship,-3),new(ship,81),new(ship+52,-3),new(ship,-3));
        Quad(teal,new(ship-7,-3),new(ship-7,60),new(ship-52,-3),new(ship-7,-3));
        Quad(paper,new(214,-35),new(226,46),new(250,46),new(262,-35));
        Bar(Echo ? teal : dim,218,50,40,22);
        if (Echo) Quad(teal,new(212,65),new(113,82),new(113,47),new(212,56));
        for (int i = 0; i < 3; i++) Bar(Channel ? teal : dim, -304+i*40,-34,12,16+i*6);
        // A permanent pair of pennants for each region, one per passage.
        for (int i = 0; i < 6; i++)
        {
            if (!ProgressData.HasSeal((i+1)*5)) continue;
            float x = -332 + i*32;
            Bar(paper,x,19,3,49);
            Quad(i < 3 ? teal : paper,new(x,68),new(x+25,60),new(x,51),new(x,68));
        }
    }
}
