using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.XamlIl.Runtime;

namespace CompiledAvaloniaXaml;

/// <summary>
/// The service context Avalonia's XAML compiler gives every compiled view. Rewritten by hand: the
/// decompiled copy had invalid explicit-interface modifiers and lost members to trimming.
/// </summary>
[CompilerGenerated]
internal class XamlIlContext
{
	[CompilerGenerated]
	public class Context<TTarget> : IRootObjectProvider, IAvaloniaXamlIlParentStackProvider, ITypeDescriptorContext, IProvideValueTarget, IUriContext, IServiceProvider, IAvaloniaXamlIlEagerParentStackProvider
	{
		public TTarget RootObject;

		public object IntermediateRoot;

		private readonly IServiceProvider _sp;

		private readonly IServiceProvider _innerSp;

		private readonly object[] _staticProviders;

		public List<object> ParentsStack;

		private readonly IEnumerable<object> _parentStackEnumerable;

		public object ProvideTargetObject;

		public object ProvideTargetProperty;

		private Uri _baseUri;

		public INameScope AvaloniaNameScope;

		object IRootObjectProvider.RootObject
		{
			get
			{
				if (RootObject != null) return RootObject;
				return (_sp?.GetService(typeof(IRootObjectProvider)) as IRootObjectProvider)?.RootObject;
			}
		}

		object IRootObjectProvider.IntermediateRootObject => IntermediateRoot ?? ((IRootObjectProvider)this).RootObject;

		IEnumerable<object> IAvaloniaXamlIlParentStackProvider.Parents => _parentStackEnumerable;

		IContainer ITypeDescriptorContext.Container => null;

		object ITypeDescriptorContext.Instance => null;

		PropertyDescriptor ITypeDescriptorContext.PropertyDescriptor => null;

		bool ITypeDescriptorContext.OnComponentChanging() => false;

		void ITypeDescriptorContext.OnComponentChanged() { }

		object IProvideValueTarget.TargetObject => ProvideTargetObject;

		object IProvideValueTarget.TargetProperty => ProvideTargetProperty;

		public Uri BaseUri
		{
			get => _baseUri;
			set => _baseUri = value;
		}

		IReadOnlyList<object> IAvaloniaXamlIlEagerParentStackProvider.DirectParentsStack => ParentsStack;

		IAvaloniaXamlIlEagerParentStackProvider IAvaloniaXamlIlEagerParentStackProvider.ParentProvider =>
			(_sp?.GetService(typeof(IAvaloniaXamlIlParentStackProvider)) as IAvaloniaXamlIlParentStackProvider)?.AsEagerParentStackProvider();

		public object GetService(Type serviceType)
		{
			if (_innerSp?.GetService(serviceType) is { } inner) return inner;
			if (serviceType == typeof(IRootObjectProvider) || serviceType == typeof(IAvaloniaXamlIlParentStackProvider)
				|| serviceType == typeof(ITypeDescriptorContext) || serviceType == typeof(IProvideValueTarget)
				|| serviceType == typeof(IUriContext))
			{
				return this;
			}
			if (_staticProviders != null)
			{
				foreach (var provider in _staticProviders)
				{
					if (serviceType.IsAssignableFrom(provider.GetType())) return provider;
				}
			}
			return _sp?.GetService(serviceType);
		}

		public Context(IServiceProvider P_0, object[] P_1, string P_2)
		{
			_sp = P_0;
			_staticProviders = P_1;
			if (P_2 != null) _baseUri = new Uri(P_2);
			ParentsStack = new List<object>();
			_parentStackEnumerable = new ParentStackEnumerable(ParentsStack, _sp);
			AvaloniaNameScope = (INameScope)P_0?.GetService(typeof(INameScope));
			_innerSp = XamlIlRuntimeHelpers.CreateInnerServiceProviderV1(this);
		}

		public void PushParent(object P_0)
		{
			ParentsStack.Add(P_0);
			ProvideTargetObject = P_0;
		}

		public void PopParent()
		{
			int last = ParentsStack.Count - 1;
			ParentsStack.RemoveAt(last);
			ProvideTargetObject = last == 0 ? null : ParentsStack[last - 1];
		}
	}

	/// <summary>The parents of the object being built: this view's own stack, then whoever built it.</summary>
	[CompilerGenerated]
	private class ParentStackEnumerable(List<object> parents, IServiceProvider outer) : IEnumerable<object>
	{
		public IEnumerator<object> GetEnumerator()
		{
			for (int i = parents.Count - 1; i >= 0; i--) yield return parents[i];
			if (outer?.GetService(typeof(IAvaloniaXamlIlParentStackProvider)) is IAvaloniaXamlIlParentStackProvider provider)
			{
				foreach (var parent in provider.Parents) yield return parent;
			}
		}

		IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	}
}
