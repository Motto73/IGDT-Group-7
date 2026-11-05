using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// TerrainSplatTest handles terrain blood/explosion/etc splats. Uses attached computeshaders for super efficient splatting.
/// </summary>
[RequireComponent(typeof(MeshRenderer))]
public class TerrainSplatTest : MonoBehaviour
{
    [Header("Settings")]
    public int TextureSize = 1024;
    public Material BakePosMaterial;
    public ComputeShader CleanupBakePos;
    public ComputeShader BleederCompute;
    public ComputeShader[] Computes;
    [Header("Debug")]
    public RenderTexture rt_Positions;
    public RenderTexture rt_Damage;
    public RenderTexture rt_LUT;

    private Material mat;

    private List<Bleeder> bleeders = new List<Bleeder>();
    private List<Vector3> particleHits = new List<Vector3>();
    private float updateParticlesInterval = 0.1f;
    private float updateParticlesTimer = 0;



    void Start()
    {
        Init();
    }

    public void Init()
    {
        //First off, create 3 render textures
        //One for storing world space positions for each pixel
        //Second to store the processed world space positions into a lookup table (LUT) (Kinda wish 1 texture was enough but idk how to do it without pingponging)
        //Third for storing the actual texture for blood/explosions/other
        rt_Positions = new RenderTexture(TextureSize, TextureSize, 11)
        {
            graphicsFormat = GraphicsFormat.R32G32B32A32_SFloat,    //32bit float to store accurate world positions
            enableRandomWrite = true,
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            name = "POSITIONS"
        };
        rt_LUT = new RenderTexture(TextureSize, TextureSize, 11)
        {
            graphicsFormat = GraphicsFormat.R32G32B32A32_SFloat,
            enableRandomWrite = true,
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            name = "LOOKUP"
        };
        rt_LUT.Create();
        rt_Damage = new RenderTexture(TextureSize, TextureSize, 0)
        {
            enableRandomWrite = true,
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            name = "STAINS"
        };
        rt_Damage.Create();

        //MAke absolutely sure they are clear before use
        ClearRenderTexture(rt_Positions);
        ClearRenderTexture(rt_LUT);

        //Next, bake world positions into the created texture
        //This takes every pixel on the texture, checks where it is in the world, and saves that XYZ into RGB channel
        var cmd = new CommandBuffer();
        cmd.SetRenderTarget(rt_Positions);
        cmd.ClearRenderTarget(true, true, Color.clear);
        cmd.DrawRenderer(GetComponent<Renderer>(), BakePosMaterial);
        Graphics.ExecuteCommandBuffer(cmd);
        cmd.Release();

        //Did this in an earlier project and noticed that the edges are kinda messed up, so we can dilate the texture to cover edges
        int kernel = CleanupBakePos.FindKernel("CSMain");
        CleanupBakePos.SetTexture(kernel, "Positions", rt_Positions);
        CleanupBakePos.SetTexture(kernel, "UVLUT", rt_LUT);
        int threadGroupsX = Mathf.CeilToInt(rt_Positions.width / 8.0f);
        int threadGroupsY = Mathf.CeilToInt(rt_Positions.height / 8.0f);
        CleanupBakePos.Dispatch(kernel, threadGroupsX, threadGroupsY, 1);

        //Save a reference to the material as well, and assign texture to it
        mat = GetComponent<Renderer>().material;
        mat.SetTexture("_Damage", rt_Damage);
    }

    private void OnDestroy()
    {
        //IDk if this is necessary, but clear textures from memory when destroyed
        rt_Positions?.Release();
        rt_Damage?.Release();
    }

    public void ApplySplat(SplatType st, Vector3 sp, float radius)
    {
        var SplatApplier = GetSplatApplier(st);

        int kernel = SplatApplier.FindKernel("CSMain");

        SplatApplier.SetTexture(kernel, "Result", rt_Damage);
        SplatApplier.SetTexture(kernel, "UVLUT", rt_LUT);

        SplatApplier.SetVector("DataVector", new Vector4(sp.x, sp.y, sp.z, radius));

        int threadGroupsX = Mathf.CeilToInt(rt_Damage.width / 8.0f);
        int threadGroupsY = Mathf.CeilToInt(rt_Damage.height / 8.0f);

        SplatApplier.Dispatch(kernel, threadGroupsX, threadGroupsY, 1);
    }

    public void ApplyBleeders()
    {
        var bl = new Vector4[bleeders.Count];
        for (int i = 0; i < bleeders.Count; i++)
        {
            bleeders[i].Update(Time.deltaTime);
            bl[i] = new Vector4(bleeders[i].Position.x, bleeders[i].Position.y, bleeders[i].Position.z, bleeders[i].GetSize());
        }

        int kernel = BleederCompute.FindKernel("CSMain");

        BleederCompute.SetTexture(kernel, "Result", rt_Damage);
        BleederCompute.SetTexture(kernel, "UVLUT", rt_LUT);

        BleederCompute.SetVectorArray("Bleeders", bl);
        BleederCompute.SetInt("BleederCount", bl.Length);

        int threadGroupsX = Mathf.CeilToInt(rt_Damage.width / 8.0f);
        int threadGroupsY = Mathf.CeilToInt(rt_Damage.height / 8.0f);

        BleederCompute.Dispatch(kernel, threadGroupsX, threadGroupsY, 1);
    }

    public void ApplyParticles()
    {
        //TODO!! Error that causes the entire goddamn map to be covered
        //return;
        var min = Math.Min(particleHits.Count, 32);
        var bl = new Vector4[min];
        for (int i = 0; i < min; i++)
        {
            bl[i] = new Vector4(particleHits[i].x, particleHits[i].y, particleHits[i].z, .2f);
        }


        int kernel = BleederCompute.FindKernel("CSMain");

        BleederCompute.SetTexture(kernel, "Result", rt_Damage);
        BleederCompute.SetTexture(kernel, "UVLUT", rt_LUT);

        BleederCompute.SetVectorArray("Bleeders", bl);
        BleederCompute.SetInt("BleederCount", bl.Length);

        int threadGroupsX = Mathf.CeilToInt(rt_Damage.width / 8.0f);
        int threadGroupsY = Mathf.CeilToInt(rt_Damage.height / 8.0f);

        BleederCompute.Dispatch(kernel, threadGroupsX, threadGroupsY, 1);
    }

    public void AddBleeder(Vector3 pos, float start, float end, float time)
    {
        bleeders.Add(new Bleeder(pos, start, end, time));
    }

    public void Update()
    {
        if (bleeders.Count > 0)
            ApplyBleeders();
        //Clear finished bleeders
        for (int i = bleeders.Count -1; i >= 0; i--)
        {
            if (bleeders[i].Finished)
                bleeders.RemoveAt(i);
        }
        //Update particles
        updateParticlesTimer += Time.deltaTime;
        if(updateParticlesTimer > updateParticlesInterval)
        {
            updateParticlesTimer = 0;
            if(particleHits.Count > 0)
            {
                ApplyParticles();
                particleHits.Clear();
            }
        }
    }


    List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
    private void OnParticleCollision(GameObject other)
    {
        if (other.tag != "Bloody") return;

        int numCollisionEvents = other.GetComponent<ParticleSystem>().GetCollisionEvents(gameObject, collisionEvents);

        int i = 0;

        while (i < numCollisionEvents)
        {
            Vector3 pos = collisionEvents[i].intersection;
            particleHits.Add(pos);
            i++;
        }
    }

    ComputeShader GetSplatApplier(SplatType st)
    {
        try
        {
            return Computes[(int)st];
        }
        catch (Exception exc)
        {
            Debug.LogError($"No splat applier for ID: {st}/{(int)st}");
            Debug.LogError(exc);
        }
        return null;
    }

    void ClearRenderTexture(RenderTexture rt)
    {
        RenderTexture previous = RenderTexture.active;

        RenderTexture.active = rt;
        GL.Clear(false, true, Color.clear);

        RenderTexture.active = previous;
    }

    private class Bleeder
    {
        public Vector3 Position;
        public float StartSize;
        public float EndSize;
        public float Duration; 
        public float Timer;
        public bool Finished;

        public Bleeder(Vector3 pos, float start, float end, float time)
        {
            Position = pos;
            StartSize = start;
            EndSize = end;
            Duration = time;
            Timer = 0;
            Finished = false;
        }

        public void Update(float dt)
        {
            Timer += dt;
            if(Timer >= Duration)
                Finished = true;

        }

        public float GetSize()
        {
            return Math.Clamp(Mathf.Lerp(StartSize, EndSize, Mathf.Clamp01(Timer / Duration)), 0, 10);
        }
    }
    public enum SplatType
    {
        Blood,
        Explosion,
        Bullet,
        Poison
    }
}
