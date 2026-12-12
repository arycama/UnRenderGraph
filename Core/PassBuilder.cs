using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PassBuilder : IDisposable
{
	public RenderGraph RenderGraph { get; }

	public string Name { get; set; }
	public string Group { get; set; }
	public int Index { get; set; } = -1;
	public ViewHandle ViewHandle { get; set; } = new(-1);
	public IRenderPass RenderPass { get; private set; }
	public List<ResourceHandle> Resources { get; } = new();
	public List<RtHandle> Inputs { get; } = new();
	public List<RtHandle> Outputs { get; } = new();
	public List<ResourceHandle> UavOutputs { get; } = new();
	public List<GlobalKeyword> Keywords { get; } = new();
	public RtHandle DepthStencil { get; set; } = new(-1, default, false);
	public int DepthSlice { get; set; } = -1;
	public int MipLevel { get; set; } = 0;

	public PassBuilder(RenderGraph renderGraph)
	{
		RenderGraph = renderGraph;
	}

	public void AddResources(ReadOnlySpan<Type> types)
	{
		foreach (var type in types)
			if (RenderGraph.TryGetResource(type, out var resource))
				resource.SetData(this);
	}

	public void AddResource<T>() where T : IRenderResource
	{
		if (RenderGraph.TryGetResource<T>(out var resource))
			resource.SetData(this);
	}

	public void AddResources<T0, T1>() where T0 : IRenderResource where T1 : IRenderResource
	{
		AddResource<T0>();
		AddResource<T1>();
	}

	public void AddResources<T0, T1, T2>() where T0 : IRenderResource where T1 : IRenderResource where T2 : IRenderResource
	{
		AddResource<T0>();
		AddResources<T1, T2>();
	}

	public void AddResources<T0, T1, T2, T3>() where T0 : IRenderResource where T1 : IRenderResource where T2 : IRenderResource where T3 : IRenderResource
	{
		AddResource<T0>();
		AddResources<T1, T2, T3>();
	}

	public void AddResources<T0, T1, T2, T3, T4>() where T0 : IRenderResource where T1 : IRenderResource where T2 : IRenderResource where T3 : IRenderResource where T4 : IRenderResource
	{
		AddResource<T0>();
		AddResources<T1, T2, T3, T4>();
	}

	public void AddResources<T0, T1, T2, T3, T4, T5>() where T0 : IRenderResource where T1 : IRenderResource where T2 : IRenderResource where T3 : IRenderResource where T4 : IRenderResource where T5 : IRenderResource
	{
		AddResource<T0>();
		AddResources<T1, T2, T3, T4, T5>();
	}

	public void AddResources<T0, T1, T2, T3, T4, T5, T6>() where T0 : IRenderResource where T1 : IRenderResource where T2 : IRenderResource where T3 : IRenderResource where T4 : IRenderResource where T5 : IRenderResource where T6 : IRenderResource
	{
		AddResource<T0>();
		AddResources<T1, T2, T3, T4, T5, T6>();
	}

	public void AddResources<T0, T1, T2, T3, T4, T5, T6, T7>() where T0 : IRenderResource where T1 : IRenderResource where T2 : IRenderResource where T3 : IRenderResource where T4 : IRenderResource where T5 : IRenderResource where T6 : IRenderResource where T7 : IRenderResource
	{
		AddResource<T0>();
		AddResources<T1, T2, T3, T4, T5, T6, T7>();
	}

	public void AddResource(ResourceHandle resource) => Resources.Add(resource);

	public void AddResource(ResourceHandle resource, int propertyId) => Resources.Add(new(resource.index, resource.type, propertyId, resource.isPersistent));

	public void AddResource(string propertyName, ResourceHandle resource) => AddResource(resource, Shader.PropertyToID(propertyName));

	public void AddResources(Span<ResourceHandle> resources)
	{
		foreach (var resource in resources)
			AddResource(resource);
	}

	public void AddOutput(RtHandle output) => Outputs.Add(output);

	public void AddOutputs(ReadOnlySpan<RtHandle> outputs)
	{
		foreach (var output in outputs)
			AddOutput(output);
	}

	public void AddUavOutput(ResourceHandle output) => UavOutputs.Add(output);
	public void AddUavOutput(ResourceHandle output, int propertyId) => UavOutputs.Add(new(output.index, output.type, propertyId, output.isPersistent));
	public void AddUavOutput(string propertyId, ResourceHandle output) => AddUavOutput(output, Shader.PropertyToID(propertyId));

	public void AddUavOutputs(ReadOnlySpan<ResourceHandle> outputs)
	{
		foreach (var output in outputs)
			AddUavOutput(output);
	}

	public void AddInput(RtHandle input) => Inputs.Add(input);

	public void AddInputs(ReadOnlySpan<RtHandle> inputs)
	{
		foreach (var input in inputs)
			AddInput(input);
	}

	public void AddKeyword(string keyword) => Keywords.Add(GlobalKeyword.Create(keyword));

	public void AddKeyword(bool condition, string keyword)
	{
		if (condition)
			AddKeyword(keyword);
	}

	public void AddKeywords(ReadOnlySpan<string> keywords)
	{
		foreach (var keyword in keywords)
			AddKeyword(keyword);
	}

	public void ReleasePersistentResource(ResourceHandle resource)
	{
		RenderGraph.ReleasePersistentResource(resource);
	}

	public void SetRenderFunction<T>(T data, Action<CommandBuffer, T> render) => RenderPass = new RenderPass<T>(data, render);

	public void Dispose()
	{
		RenderGraph.SetRenderPass(this);
		Name = default;
		Group = default;
		ViewHandle = new(-1);
		Index = -1;
		DepthSlice = -1;
		MipLevel = 0;
		DepthStencil = new(-1, default, false);
		RenderPass = null;
		Resources.Clear();
		Outputs.Clear();
		UavOutputs.Clear();
		Inputs.Clear();
		Keywords.Clear();
	}
}