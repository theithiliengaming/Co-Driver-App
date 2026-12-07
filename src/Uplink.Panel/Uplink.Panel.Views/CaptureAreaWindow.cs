using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.MarkupExtensions.CompiledBindings;
using Avalonia.Markup.Xaml.XamlIl.Runtime;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.Immutable;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using CompiledAvaloniaXaml;
using Uplink.Capture;
using Uplink.Panel.ViewModels;

namespace Uplink.Panel.Views;

public class CaptureAreaWindow : Window
{
	private ZoomPan _view = new ZoomPan(1.0, 0.0, 0.0);

	private ProbeFrame? _frame;

	private readonly List<Rectangle> _bands = new List<Rectangle>();

	private Point? _dragFrom;

	private ZoomPan _viewAtDrag;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button FitButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button OneButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button TwoButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button FourButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button EightButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button OrientationLineButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button LocalLineButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button GlobalLineButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Border Stage;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Canvas PreviewCanvas;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal TextBlock PixelText;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button FindButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button GrabButton;

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	internal Button CloseButton;

	[CompilerGenerated]
	private static Action<object> _0021XamlIlPopulateOverride;

	public CaptureAreaWindow()
	{
		InitializeComponent();
		Button button = this.FindControl<Button>("GrabButton");
		if (button != null)
		{
			button.Click += async (object? _, RoutedEventArgs _) =>
			{
				await OffThreadAsync((CaptureAreaViewModel model) =>
				{
					model.Grab();
				});
			};
		}
		Button button2 = this.FindControl<Button>("FindButton");
		if (button2 != null)
		{
			button2.Click += async (object? _, RoutedEventArgs _) =>
			{
				await OffThreadAsync((CaptureAreaViewModel model) =>
				{
					model.Find();
				});
			};
		}
		Button button3 = this.FindControl<Button>("CloseButton");
		if (button3 != null)
		{
			button3.Click += (object? _, RoutedEventArgs _) =>
			{
				Close();
			};
		}
		DataContextChanged += (object? _, EventArgs _) =>
		{
			if (DataContext is CaptureAreaViewModel captureAreaViewModel)
			{
				captureAreaViewModel.FrameGrabbed += (ProbeFrame frame) =>
				{
					Dispatcher.UIThread.Post(() =>
					{
						Render(frame);
					});
				};
				captureAreaViewModel.PropertyChanged += (object? obj, PropertyChangedEventArgs e) =>
				{
					bool flag;
					switch (e.PropertyName)
					{
					case "OrientationY":
					case "LocalY":
					case "GlobalY":
					case "LineHeight":
						flag = true;
						break;
					default:
						flag = false;
						break;
					}
					if (flag)
					{
						DrawBands();
					}
				};
			}
		};
		Border stage = this.FindControl<Border>("Stage");
		stage.PointerWheelChanged += (object? _, PointerWheelEventArgs e) =>
		{
			Point position = e.GetPosition(stage);
			Show(_view.ZoomTo(_view.Zoom * ((e.Delta.Y > 0.0) ? 1.25 : 0.8), position.X, position.Y));
			e.Handled = true;
		};
		stage.PointerPressed += (object? _, PointerPressedEventArgs e) =>
		{
			if (e.ClickCount == 2)
			{
				FitView();
			}
			else
			{
				_dragFrom = e.GetPosition(stage);
				_viewAtDrag = _view;
				e.Pointer.Capture(stage);
			}
		};
		stage.PointerReleased += (object? _, PointerReleasedEventArgs e) =>
		{
			_dragFrom = null;
			e.Pointer.Capture(null);
		};
		stage.PointerMoved += (object? _, PointerEventArgs e) =>
		{
			Point position = e.GetPosition(stage);
			Point? dragFrom = _dragFrom;
			if (dragFrom.HasValue)
			{
				Point valueOrDefault = dragFrom.GetValueOrDefault();
				Show(_viewAtDrag.PanBy(position.X - valueOrDefault.X, position.Y - valueOrDefault.Y));
			}
			ProbeFrame frame = _frame;
			(int, int)? tuple = (((object)frame != null) ? _view.PixelAt(position.X, position.Y, frame.Width, frame.Height) : (((int, int)?)null));
			TextBlock textBlock = this.FindControl<TextBlock>("PixelText");
			if (textBlock != null)
			{
				string text;
				if (tuple.HasValue)
				{
					(int, int) valueOrDefault2 = tuple.GetValueOrDefault();
					text = $"pixel {valueOrDefault2.Item1}, {valueOrDefault2.Item2}";
				}
				else
				{
					text = "—";
				}
				textBlock.Text = text;
			}
		};
		stage.SizeChanged += (object? _, SizeChangedEventArgs _) =>
		{
			if ((object)_frame != null && _view.Zoom == 1.0 && _view.X == 0.0)
			{
				FitView();
			}
		};
		Button("FitButton", FitView);
		Button("OneButton", () =>
		{
			ZoomCentred(1.0);
		});
		Button("TwoButton", () =>
		{
			ZoomCentred(2.0);
		});
		Button("FourButton", () =>
		{
			ZoomCentred(4.0);
		});
		Button("EightButton", () =>
		{
			ZoomCentred(8.0);
		});
		Button("OrientationLineButton", () =>
		{
			OnLine((CaptureAreaViewModel m) => m.OrientationY);
		});
		Button("LocalLineButton", () =>
		{
			OnLine((CaptureAreaViewModel m) => m.LocalY);
		});
		Button("GlobalLineButton", () =>
		{
			OnLine((CaptureAreaViewModel m) => m.GlobalY);
		});
		void Button(string name, Action act)
		{
			Button button4 = this.FindControl<Button>(name);
			if (button4 != null)
			{
				button4.Click += (object? _, RoutedEventArgs _) =>
				{
					act();
				};
			}
		}
	}

	private void FitView()
	{
		ProbeFrame frame = _frame;
		if ((object)frame != null)
		{
			Show(ZoomPan.Fit(Stage.Bounds.Width, Stage.Bounds.Height, frame.Width, frame.Height));
		}
	}

	private void ZoomCentred(double zoom)
	{
		Show(_view.ZoomTo(zoom, Stage.Bounds.Width / 2.0, Stage.Bounds.Height / 2.0));
	}

	private void OnLine(Func<CaptureAreaViewModel, int> line)
	{
		ProbeFrame frame = _frame;
		if ((object)frame != null && DataContext is CaptureAreaViewModel captureAreaViewModel)
		{
			Show(ZoomPan.OnLine(Stage.Bounds.Width, Stage.Bounds.Height, frame.Width, line(captureAreaViewModel), captureAreaViewModel.LineHeight));
		}
	}

	private void Show(ZoomPan view)
	{
		_view = view;
		Canvas canvas = this.FindControl<Canvas>("PreviewCanvas");
		if (canvas == null)
		{
			return;
		}
		canvas.RenderTransform = new MatrixTransform(Matrix.CreateScale(view.Zoom, view.Zoom) * Matrix.CreateTranslation(view.X, view.Y));
		foreach (Rectangle band in _bands)
		{
			band.StrokeThickness = Math.Max(1.0 / view.Zoom, 0.04);
		}
	}

	private async Task OffThreadAsync(Action<CaptureAreaViewModel> work)
	{
		object dataContext = DataContext;
		CaptureAreaViewModel model = dataContext as CaptureAreaViewModel;
		if (model == null)
		{
			return;
		}
		Button[] buttons = new Button[2]
		{
			this.FindControl<Button>("GrabButton"),
			this.FindControl<Button>("FindButton")
		};
		Button[] array = buttons;
		foreach (Button button in array)
		{
			if (button != null)
			{
				button.IsEnabled = false;
			}
		}
		try
		{
			await Task.Run(() =>
			{
				work(model);
			});
		}
		finally
		{
			array = buttons;
			foreach (Button button2 in array)
			{
				if (button2 != null)
				{
					button2.IsEnabled = true;
				}
			}
		}
	}

	private void Render(ProbeFrame frame)
	{
		Canvas canvas = this.FindControl<Canvas>("PreviewCanvas");
		if (canvas == null || !(DataContext is CaptureAreaViewModel))
		{
			return;
		}
		canvas.Children.Clear();
		_bands.Clear();
		if (frame.Ok && frame.Width > 0 && frame.Height > 0)
		{
			ProbeFrame frame2 = _frame;
			bool num = (object)frame2 != null && frame2.Width == frame.Width && frame2.Height == frame.Height;
			_frame = frame;
			canvas.Width = frame.Width;
			canvas.Height = frame.Height;
			Image image = new Image
			{
				Source = ToBitmap(frame),
				Width = frame.Width,
				Height = frame.Height
			};
			RenderOptions.SetBitmapInterpolationMode(image, BitmapInterpolationMode.None);
			Canvas.SetLeft(image, 0.0);
			Canvas.SetTop(image, 0.0);
			canvas.Children.Add(image);
			DrawBands();
			if (num)
			{
				Show(_view);
			}
			else
			{
				FitView();
			}
		}
	}

	private void DrawBands()
	{
		Canvas canvas = this.FindControl<Canvas>("PreviewCanvas");
		if (canvas == null)
		{
			return;
		}
		ProbeFrame frame = _frame;
		if ((object)frame == null || !(DataContext is CaptureAreaViewModel captureAreaViewModel))
		{
			return;
		}
		foreach (Rectangle band in _bands)
		{
			canvas.Children.Remove(band);
		}
		_bands.Clear();
		Band(canvas, captureAreaViewModel.OrientationY, captureAreaViewModel.LineHeight, frame.Width, Color.FromRgb(255, 0, 255));
		Band(canvas, captureAreaViewModel.LocalY, captureAreaViewModel.LineHeight, frame.Width, Color.FromRgb(255, 255, 0));
		Band(canvas, captureAreaViewModel.GlobalY, captureAreaViewModel.LineHeight, frame.Width, Color.FromRgb(0, 255, 0));
		foreach (Rectangle band2 in _bands)
		{
			band2.StrokeThickness = Math.Max(1.0 / _view.Zoom, 0.04);
		}
	}

	private void Band(Canvas canvas, int y, int height, int width, Color colour)
	{
		Rectangle rectangle = new Rectangle
		{
			Stroke = new SolidColorBrush(colour),
			StrokeThickness = 1.0,
			Fill = Brushes.Transparent,
			Width = width,
			Height = Math.Max(1, height)
		};
		Canvas.SetLeft(rectangle, 0.0);
		Canvas.SetTop(rectangle, y);
		canvas.Children.Add(rectangle);
		_bands.Add(rectangle);
	}

	private unsafe static WriteableBitmap ToBitmap(ProbeFrame frame)
	{
		WriteableBitmap writeableBitmap = new WriteableBitmap(new PixelSize(frame.Width, frame.Height), new Vector(96.0, 96.0), PixelFormat.Bgra8888, AlphaFormat.Opaque);
		using ILockedFramebuffer lockedFramebuffer = writeableBitmap.Lock();
		int num = frame.Bgra.Length / frame.Height;
		for (int i = 0; i < frame.Height; i++)
		{
			Span<byte> span = frame.Bgra.AsSpan(i * num, Math.Min(num, frame.Width * 4));
			Span<byte> destination = new Span<byte>((void*)(lockedFramebuffer.Address + i * lockedFramebuffer.RowBytes), lockedFramebuffer.RowBytes);
			span.CopyTo(destination);
		}
		return writeableBitmap;
	}

	[GeneratedCode("Avalonia.Generators.NameGenerator.InitializeComponentCodeGenerator", "11.3.18.0")]
	[ExcludeFromCodeCoverage]
	public void InitializeComponent(bool loadXaml = true)
	{
		if (loadXaml)
		{
			_0021XamlIlPopulateTrampoline(this);
		}
		INameScope nameScope = this.FindNameScope();
		FitButton = ((nameScope != null) ? nameScope.Find<Button>("FitButton") : null);
		OneButton = ((nameScope != null) ? nameScope.Find<Button>("OneButton") : null);
		TwoButton = ((nameScope != null) ? nameScope.Find<Button>("TwoButton") : null);
		FourButton = ((nameScope != null) ? nameScope.Find<Button>("FourButton") : null);
		EightButton = ((nameScope != null) ? nameScope.Find<Button>("EightButton") : null);
		OrientationLineButton = ((nameScope != null) ? nameScope.Find<Button>("OrientationLineButton") : null);
		LocalLineButton = ((nameScope != null) ? nameScope.Find<Button>("LocalLineButton") : null);
		GlobalLineButton = ((nameScope != null) ? nameScope.Find<Button>("GlobalLineButton") : null);
		Stage = ((nameScope != null) ? nameScope.Find<Border>("Stage") : null);
		PreviewCanvas = ((nameScope != null) ? nameScope.Find<Canvas>("PreviewCanvas") : null);
		PixelText = ((nameScope != null) ? nameScope.Find<TextBlock>("PixelText") : null);
		FindButton = ((nameScope != null) ? nameScope.Find<Button>("FindButton") : null);
		GrabButton = ((nameScope != null) ? nameScope.Find<Button>("GrabButton") : null);
		CloseButton = ((nameScope != null) ? nameScope.Find<Button>("CloseButton") : null);
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulate(IServiceProvider P_0, CaptureAreaWindow P_1)
	{
		XamlIlContext.Context<CaptureAreaWindow> context = new XamlIlContext.Context<CaptureAreaWindow>(P_0, new object[1] { _0021AvaloniaResources.NamespaceInfo_003A_002FViews_002FCaptureAreaWindow_002Eaxaml.Singleton }, "avares://Uplink.Panel/Views/CaptureAreaWindow.axaml")
		{
			RootObject = P_1,
			IntermediateRoot = P_1
		};
		((ISupportInitialize)P_1).BeginInit();
		context.PushParent(P_1);
		P_1.Title = "Capture area";
		P_1.Width = 1040.0;
		P_1.Height = 720.0;
		P_1.Background = new ImmutableSolidColorBrush(4278851611u);
		P_1.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Styles styles = P_1.Styles;
		Style style = new Style();
		style.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("label");
		Setter setter = new Setter();
		setter.Property = TextBlock.ForegroundProperty;
		setter.Value = new ImmutableSolidColorBrush(4287992197u);
		style.Add(setter);
		Setter setter2 = new Setter();
		setter2.Property = TextBlock.FontSizeProperty;
		setter2.Value = 11.0;
		style.Add(setter2);
		styles.Add(style);
		Styles styles2 = P_1.Styles;
		Style style2 = new Style();
		style2.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("section");
		Setter setter3 = new Setter();
		setter3.Property = TextBlock.ForegroundProperty;
		setter3.Value = new ImmutableSolidColorBrush(4284277222u);
		style2.Add(setter3);
		Setter setter4 = new Setter();
		setter4.Property = TextBlock.FontSizeProperty;
		setter4.Value = 11.0;
		style2.Add(setter4);
		Setter setter5 = new Setter();
		setter5.Property = TextBlock.FontWeightProperty;
		setter5.Value = FontWeight.Bold;
		style2.Add(setter5);
		styles2.Add(style2);
		Styles styles3 = P_1.Styles;
		Style style3 = new Style();
		style3.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("value");
		Setter setter6 = new Setter();
		setter6.Property = TextBlock.ForegroundProperty;
		setter6.Value = new ImmutableSolidColorBrush(4293321950u);
		style3.Add(setter6);
		Setter setter7 = new Setter();
		setter7.Property = TextBlock.FontFamilyProperty;
		setter7.Value = new FontFamily(((IUriContext)context).BaseUri, "Consolas, Cascadia Mono, monospace");
		style3.Add(setter7);
		styles3.Add(style3);
		Styles styles4 = P_1.Styles;
		Style style4 = new Style();
		style4.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("bad");
		Setter setter8 = new Setter();
		setter8.Property = TextBlock.ForegroundProperty;
		setter8.Value = new ImmutableSolidColorBrush(4294937210u);
		style4.Add(setter8);
		Setter setter9 = new Setter();
		setter9.Property = TextBlock.FontSizeProperty;
		setter9.Value = 11.0;
		style4.Add(setter9);
		styles4.Add(style4);
		Styles styles5 = P_1.Styles;
		Style style5 = new Style();
		style5.Selector = ((Selector?)null).OfType(typeof(TextBlock)).Class("ok");
		Setter setter10 = new Setter();
		setter10.Property = TextBlock.ForegroundProperty;
		setter10.Value = new ImmutableSolidColorBrush(4284277222u);
		style5.Add(setter10);
		Setter setter11 = new Setter();
		setter11.Property = TextBlock.FontSizeProperty;
		setter11.Value = 11.0;
		style5.Add(setter11);
		styles5.Add(style5);
		Styles styles6 = P_1.Styles;
		Style style6 = new Style();
		style6.Selector = ((Selector?)null).OfType(typeof(NumericUpDown));
		Setter setter12 = new Setter();
		setter12.Property = TemplatedControl.BackgroundProperty;
		setter12.Value = new ImmutableSolidColorBrush(4279050532u);
		style6.Add(setter12);
		Setter setter13 = new Setter();
		setter13.Property = TemplatedControl.BorderBrushProperty;
		setter13.Value = new ImmutableSolidColorBrush(4280517006u);
		style6.Add(setter13);
		Setter setter14 = new Setter();
		setter14.Property = TemplatedControl.ForegroundProperty;
		setter14.Value = new ImmutableSolidColorBrush(4293321950u);
		style6.Add(setter14);
		Setter setter15 = new Setter();
		setter15.Property = TemplatedControl.FontFamilyProperty;
		setter15.Value = new FontFamily(((IUriContext)context).BaseUri, "Consolas, Cascadia Mono, monospace");
		style6.Add(setter15);
		Setter setter16 = new Setter();
		setter16.Property = TemplatedControl.FontSizeProperty;
		setter16.Value = 12.0;
		style6.Add(setter16);
		Setter setter17 = new Setter();
		setter17.Property = Layoutable.WidthProperty;
		setter17.Value = 110.0;
		style6.Add(setter17);
		Setter setter18 = new Setter();
		setter18.Property = NumericUpDown.ShowButtonSpinnerProperty;
		setter18.Value = true;
		style6.Add(setter18);
		styles6.Add(style6);
		Styles styles7 = P_1.Styles;
		Style style7 = new Style();
		style7.Selector = ((Selector?)null).OfType(typeof(Button));
		Setter setter19 = new Setter();
		setter19.Property = TemplatedControl.BackgroundProperty;
		setter19.Value = new ImmutableSolidColorBrush(4279384641u);
		style7.Add(setter19);
		Setter setter20 = new Setter();
		setter20.Property = TemplatedControl.BorderBrushProperty;
		setter20.Value = new ImmutableSolidColorBrush(4280517006u);
		style7.Add(setter20);
		Setter setter21 = new Setter();
		setter21.Property = TemplatedControl.ForegroundProperty;
		setter21.Value = new ImmutableSolidColorBrush(4293321950u);
		style7.Add(setter21);
		Setter setter22 = new Setter();
		setter22.Property = TemplatedControl.PaddingProperty;
		setter22.Value = new Thickness(12.0, 6.0, 12.0, 6.0);
		style7.Add(setter22);
		styles7.Add(style7);
		Styles styles8 = P_1.Styles;
		Style style8 = new Style();
		style8.Selector = ((Selector?)null).OfType(typeof(Border)).Class("card");
		Setter setter23 = new Setter();
		setter23.Property = Border.BackgroundProperty;
		setter23.Value = new ImmutableSolidColorBrush(4279050532u);
		style8.Add(setter23);
		Setter setter24 = new Setter();
		setter24.Property = Border.BorderBrushProperty;
		setter24.Value = new ImmutableSolidColorBrush(4279712063u);
		style8.Add(setter24);
		Setter setter25 = new Setter();
		setter25.Property = Border.BorderThicknessProperty;
		setter25.Value = new Thickness(1.0, 1.0, 1.0, 1.0);
		style8.Add(setter25);
		Setter setter26 = new Setter();
		setter26.Property = Border.CornerRadiusProperty;
		setter26.Value = new CornerRadius(4.0, 4.0, 4.0, 4.0);
		style8.Add(setter26);
		Setter setter27 = new Setter();
		setter27.Property = Decorator.PaddingProperty;
		setter27.Value = new Thickness(10.0, 10.0, 10.0, 10.0);
		style8.Add(setter27);
		styles8.Add(style8);
		Grid grid2;
		Grid grid = (grid2 = new Grid());
		((ISupportInitialize)grid).BeginInit();
		P_1.Content = grid;
		Grid grid4;
		Grid grid3 = (grid4 = grid2);
		context.PushParent(grid4);
		Grid grid5 = grid4;
		grid5.Margin = new Thickness(14.0, 14.0, 14.0, 14.0);
		RowDefinitions rowDefinitions = new RowDefinitions();
		rowDefinitions.Capacity = 3;
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions.Add(new RowDefinition(new GridLength(1.0, GridUnitType.Star)));
		rowDefinitions.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid5.RowDefinitions = rowDefinitions;
		Controls children = grid5.Children;
		StackPanel stackPanel2;
		StackPanel stackPanel = (stackPanel2 = new StackPanel());
		((ISupportInitialize)stackPanel).BeginInit();
		children.Add(stackPanel);
		StackPanel stackPanel4;
		StackPanel stackPanel3 = (stackPanel4 = stackPanel2);
		context.PushParent(stackPanel4);
		StackPanel stackPanel5 = stackPanel4;
		Grid.SetRow(stackPanel5, 0);
		stackPanel5.Spacing = 4.0;
		stackPanel5.Margin = new Thickness(0.0, 0.0, 0.0, 10.0);
		Controls children2 = stackPanel5.Children;
		TextBlock textBlock2;
		TextBlock textBlock = (textBlock2 = new TextBlock());
		((ISupportInitialize)textBlock).BeginInit();
		children2.Add(textBlock);
		textBlock2.Classes.Add("section");
		textBlock2.Text = "CAPTURE AREA";
		((ISupportInitialize)textBlock2).EndInit();
		Controls children3 = stackPanel5.Children;
		TextBlock textBlock4;
		TextBlock textBlock3 = (textBlock4 = new TextBlock());
		((ISupportInitialize)textBlock3).BeginInit();
		children3.Add(textBlock3);
		textBlock4.Classes.Add("label");
		textBlock4.TextWrapping = TextWrapping.Wrap;
		textBlock4.Text = "Where the HUD box is inside the game window. Screen resolutions differ, and a box over the wrong pixels does not fail loudly - it records nothing, or records well-formed wrong numbers. Find the HUD looks for it in the corner of the game window - its position, and its size on a screen taller than 1440 px - and fills in the numbers. Grab a frame and check all three lines decode, then Apply.";
		((ISupportInitialize)textBlock4).EndInit();
		Controls children4 = stackPanel5.Children;
		StackPanel stackPanel7;
		StackPanel stackPanel6 = (stackPanel7 = new StackPanel());
		((ISupportInitialize)stackPanel6).BeginInit();
		children4.Add(stackPanel6);
		StackPanel stackPanel8 = (stackPanel4 = stackPanel7);
		context.PushParent(stackPanel4);
		StackPanel stackPanel9 = stackPanel4;
		stackPanel9.Orientation = Orientation.Horizontal;
		stackPanel9.Spacing = 8.0;
		Controls children5 = stackPanel9.Children;
		TextBlock textBlock6;
		TextBlock textBlock5 = (textBlock6 = new TextBlock());
		((ISupportInitialize)textBlock5).BeginInit();
		children5.Add(textBlock5);
		textBlock6.Classes.Add("label");
		textBlock6.Text = "game window:";
		((ISupportInitialize)textBlock6).EndInit();
		Controls children6 = stackPanel9.Children;
		TextBlock textBlock8;
		TextBlock textBlock7 = (textBlock8 = new TextBlock());
		((ISupportInitialize)textBlock7).BeginInit();
		children6.Add(textBlock7);
		TextBlock textBlock10;
		TextBlock textBlock9 = (textBlock10 = textBlock8);
		context.PushParent(textBlock10);
		TextBlock textBlock11 = textBlock10;
		textBlock11.Classes.Add("value");
		textBlock11.FontSize = 11.0;
		StyledProperty<string?> textProperty = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EWindowText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding = compiledBindingExtension.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock11, textProperty, binding);
		context.PopParent();
		((ISupportInitialize)textBlock9).EndInit();
		Controls children7 = stackPanel9.Children;
		Button button2;
		Button button = (button2 = new Button());
		((ISupportInitialize)button).BeginInit();
		children7.Add(button);
		Button button4;
		Button button3 = (button4 = button2);
		context.PushParent(button4);
		Button button5 = button4;
		button5.Content = "Refresh";
		StyledProperty<ICommand?> commandProperty = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension2 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002ERefreshWindowCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding2 = compiledBindingExtension2.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button5, commandProperty, binding2);
		button5.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button5.FontSize = 11.0;
		context.PopParent();
		((ISupportInitialize)button3).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel8).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel3).EndInit();
		Controls children8 = grid5.Children;
		Grid grid7;
		Grid grid6 = (grid7 = new Grid());
		((ISupportInitialize)grid6).BeginInit();
		children8.Add(grid6);
		Grid grid8 = (grid4 = grid7);
		context.PushParent(grid4);
		Grid grid9 = grid4;
		Grid.SetRow(grid9, 1);
		ColumnDefinitions columnDefinitions = new ColumnDefinitions();
		columnDefinitions.Capacity = 3;
		columnDefinitions.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(16.0, GridUnitType.Pixel)));
		columnDefinitions.Add(new ColumnDefinition(new GridLength(240.0, GridUnitType.Pixel)));
		grid9.ColumnDefinitions = columnDefinitions;
		Controls children9 = grid9.Children;
		Border border2;
		Border border = (border2 = new Border());
		((ISupportInitialize)border).BeginInit();
		children9.Add(border);
		Border border4;
		Border border3 = (border4 = border2);
		context.PushParent(border4);
		Border border5 = border4;
		Grid.SetColumn(border5, 0);
		border5.Classes.Add("card");
		Grid grid11;
		Grid grid10 = (grid11 = new Grid());
		((ISupportInitialize)grid10).BeginInit();
		border5.Child = grid10;
		Grid grid12 = (grid4 = grid11);
		context.PushParent(grid4);
		Grid grid13 = grid4;
		RowDefinitions rowDefinitions2 = new RowDefinitions();
		rowDefinitions2.Capacity = 4;
		rowDefinitions2.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions2.Add(new RowDefinition(new GridLength(1.0, GridUnitType.Star)));
		rowDefinitions2.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions2.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid13.RowDefinitions = rowDefinitions2;
		grid13.RowSpacing = 8.0;
		Controls children10 = grid13.Children;
		Grid grid15;
		Grid grid14 = (grid15 = new Grid());
		((ISupportInitialize)grid14).BeginInit();
		children10.Add(grid14);
		ColumnDefinitions columnDefinitions2 = new ColumnDefinitions();
		columnDefinitions2.Capacity = 2;
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions2.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid15.ColumnDefinitions = columnDefinitions2;
		Controls children11 = grid15.Children;
		TextBlock textBlock13;
		TextBlock textBlock12 = (textBlock13 = new TextBlock());
		((ISupportInitialize)textBlock12).BeginInit();
		children11.Add(textBlock12);
		textBlock13.Classes.Add("section");
		textBlock13.Text = "THE GRABBED BOX";
		textBlock13.VerticalAlignment = VerticalAlignment.Center;
		((ISupportInitialize)textBlock13).EndInit();
		Controls children12 = grid15.Children;
		StackPanel stackPanel11;
		StackPanel stackPanel10 = (stackPanel11 = new StackPanel());
		((ISupportInitialize)stackPanel10).BeginInit();
		children12.Add(stackPanel10);
		Grid.SetColumn(stackPanel11, 1);
		stackPanel11.Orientation = Orientation.Horizontal;
		stackPanel11.Spacing = 4.0;
		Controls children13 = stackPanel11.Children;
		Button button7;
		Button button6 = (button7 = new Button());
		((ISupportInitialize)button6).BeginInit();
		children13.Add(button6);
		button7.Name = "FitButton";
		object element = button7;
		context.AvaloniaNameScope.Register("FitButton", element);
		button7.Content = "Fit";
		button7.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button7.FontSize = 11.0;
		((ISupportInitialize)button7).EndInit();
		Controls children14 = stackPanel11.Children;
		Button button9;
		Button button8 = (button9 = new Button());
		((ISupportInitialize)button8).BeginInit();
		children14.Add(button8);
		button9.Name = "OneButton";
		element = button9;
		context.AvaloniaNameScope.Register("OneButton", element);
		button9.Content = "1:1";
		button9.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button9.FontSize = 11.0;
		((ISupportInitialize)button9).EndInit();
		Controls children15 = stackPanel11.Children;
		Button button11;
		Button button10 = (button11 = new Button());
		((ISupportInitialize)button10).BeginInit();
		children15.Add(button10);
		button11.Name = "TwoButton";
		element = button11;
		context.AvaloniaNameScope.Register("TwoButton", element);
		button11.Content = "2x";
		button11.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button11.FontSize = 11.0;
		((ISupportInitialize)button11).EndInit();
		Controls children16 = stackPanel11.Children;
		Button button13;
		Button button12 = (button13 = new Button());
		((ISupportInitialize)button12).BeginInit();
		children16.Add(button12);
		button13.Name = "FourButton";
		element = button13;
		context.AvaloniaNameScope.Register("FourButton", element);
		button13.Content = "4x";
		button13.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button13.FontSize = 11.0;
		((ISupportInitialize)button13).EndInit();
		Controls children17 = stackPanel11.Children;
		Button button15;
		Button button14 = (button15 = new Button());
		((ISupportInitialize)button14).BeginInit();
		children17.Add(button14);
		button15.Name = "EightButton";
		element = button15;
		context.AvaloniaNameScope.Register("EightButton", element);
		button15.Content = "8x";
		button15.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button15.FontSize = 11.0;
		((ISupportInitialize)button15).EndInit();
		Controls children18 = stackPanel11.Children;
		TextBlock textBlock15;
		TextBlock textBlock14 = (textBlock15 = new TextBlock());
		((ISupportInitialize)textBlock14).BeginInit();
		children18.Add(textBlock14);
		textBlock15.Classes.Add("label");
		textBlock15.Text = "line";
		textBlock15.VerticalAlignment = VerticalAlignment.Center;
		textBlock15.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		((ISupportInitialize)textBlock15).EndInit();
		Controls children19 = stackPanel11.Children;
		Button button17;
		Button button16 = (button17 = new Button());
		((ISupportInitialize)button16).BeginInit();
		children19.Add(button16);
		button17.Name = "OrientationLineButton";
		element = button17;
		context.AvaloniaNameScope.Register("OrientationLineButton", element);
		button17.Content = "orient.";
		button17.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button17.FontSize = 11.0;
		button17.BorderBrush = new ImmutableSolidColorBrush(4294902015u);
		((ISupportInitialize)button17).EndInit();
		Controls children20 = stackPanel11.Children;
		Button button19;
		Button button18 = (button19 = new Button());
		((ISupportInitialize)button18).BeginInit();
		children20.Add(button18);
		button19.Name = "LocalLineButton";
		element = button19;
		context.AvaloniaNameScope.Register("LocalLineButton", element);
		button19.Content = "local";
		button19.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button19.FontSize = 11.0;
		button19.BorderBrush = new ImmutableSolidColorBrush(4294967040u);
		((ISupportInitialize)button19).EndInit();
		Controls children21 = stackPanel11.Children;
		Button button21;
		Button button20 = (button21 = new Button());
		((ISupportInitialize)button20).BeginInit();
		children21.Add(button20);
		button21.Name = "GlobalLineButton";
		element = button21;
		context.AvaloniaNameScope.Register("GlobalLineButton", element);
		button21.Content = "global";
		button21.Padding = new Thickness(8.0, 2.0, 8.0, 2.0);
		button21.FontSize = 11.0;
		button21.BorderBrush = new ImmutableSolidColorBrush(4278255360u);
		((ISupportInitialize)button21).EndInit();
		((ISupportInitialize)stackPanel11).EndInit();
		((ISupportInitialize)grid15).EndInit();
		Controls children22 = grid13.Children;
		Border border7;
		Border border6 = (border7 = new Border());
		((ISupportInitialize)border6).BeginInit();
		children22.Add(border6);
		Grid.SetRow(border7, 1);
		border7.Name = "Stage";
		element = border7;
		context.AvaloniaNameScope.Register("Stage", element);
		border7.Background = new ImmutableSolidColorBrush(4278190080u);
		border7.BorderBrush = new ImmutableSolidColorBrush(4280517006u);
		border7.BorderThickness = new Thickness(1.0, 1.0, 1.0, 1.0);
		border7.ClipToBounds = true;
		border7.MinHeight = 180.0;
		border7.Cursor = new Cursor(StandardCursorType.Hand);
		Canvas canvas2;
		Canvas canvas = (canvas2 = new Canvas());
		((ISupportInitialize)canvas).BeginInit();
		border7.Child = canvas;
		canvas2.Name = "PreviewCanvas";
		element = canvas2;
		context.AvaloniaNameScope.Register("PreviewCanvas", element);
		canvas2.HorizontalAlignment = HorizontalAlignment.Left;
		canvas2.VerticalAlignment = VerticalAlignment.Top;
		canvas2.RenderTransformOrigin = new RelativePoint(0.0, 0.0, RelativeUnit.Absolute);
		((ISupportInitialize)canvas2).EndInit();
		((ISupportInitialize)border7).EndInit();
		Controls children23 = grid13.Children;
		Grid grid17;
		Grid grid16 = (grid17 = new Grid());
		((ISupportInitialize)grid16).BeginInit();
		children23.Add(grid16);
		Grid grid18 = (grid4 = grid17);
		context.PushParent(grid4);
		Grid grid19 = grid4;
		Grid.SetRow(grid19, 2);
		ColumnDefinitions columnDefinitions3 = new ColumnDefinitions();
		columnDefinitions3.Capacity = 3;
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		columnDefinitions3.Add(new ColumnDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid19.ColumnDefinitions = columnDefinitions3;
		grid19.ColumnSpacing = 12.0;
		Controls children24 = grid19.Children;
		TextBlock textBlock17;
		TextBlock textBlock16 = (textBlock17 = new TextBlock());
		((ISupportInitialize)textBlock16).BeginInit();
		children24.Add(textBlock16);
		textBlock17.Classes.Add("label");
		textBlock17.Text = "magenta = orientation, yellow = local, green = global";
		((ISupportInitialize)textBlock17).EndInit();
		Controls children25 = grid19.Children;
		TextBlock textBlock19;
		TextBlock textBlock18 = (textBlock19 = new TextBlock());
		((ISupportInitialize)textBlock18).BeginInit();
		children25.Add(textBlock18);
		TextBlock textBlock20 = (textBlock10 = textBlock19);
		context.PushParent(textBlock10);
		TextBlock textBlock21 = textBlock10;
		Grid.SetColumn(textBlock21, 1);
		textBlock21.Classes.Add("label");
		StyledProperty<string?> textProperty2 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension3 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EResolvedText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding3 = compiledBindingExtension3.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock21, textProperty2, binding3);
		textBlock21.TextTrimming = TextTrimming.CharacterEllipsis;
		context.PopParent();
		((ISupportInitialize)textBlock20).EndInit();
		Controls children26 = grid19.Children;
		TextBlock textBlock23;
		TextBlock textBlock22 = (textBlock23 = new TextBlock());
		((ISupportInitialize)textBlock22).BeginInit();
		children26.Add(textBlock22);
		Grid.SetColumn(textBlock23, 2);
		textBlock23.Name = "PixelText";
		element = textBlock23;
		context.AvaloniaNameScope.Register("PixelText", element);
		textBlock23.Classes.Add("value");
		textBlock23.FontSize = 11.0;
		textBlock23.Text = "—";
		((ISupportInitialize)textBlock23).EndInit();
		context.PopParent();
		((ISupportInitialize)grid18).EndInit();
		Controls children27 = grid13.Children;
		StackPanel stackPanel13;
		StackPanel stackPanel12 = (stackPanel13 = new StackPanel());
		((ISupportInitialize)stackPanel12).BeginInit();
		children27.Add(stackPanel12);
		StackPanel stackPanel14 = (stackPanel4 = stackPanel13);
		context.PushParent(stackPanel4);
		StackPanel stackPanel15 = stackPanel4;
		Grid.SetRow(stackPanel15, 3);
		stackPanel15.Spacing = 6.0;
		Controls children28 = stackPanel15.Children;
		TextBlock textBlock25;
		TextBlock textBlock24 = (textBlock25 = new TextBlock());
		((ISupportInitialize)textBlock24).BeginInit();
		children28.Add(textBlock24);
		textBlock25.Classes.Add("section");
		textBlock25.Text = "WHAT IT READ";
		((ISupportInitialize)textBlock25).EndInit();
		Controls children29 = stackPanel15.Children;
		Grid grid21;
		Grid grid20 = (grid21 = new Grid());
		((ISupportInitialize)grid20).BeginInit();
		children29.Add(grid20);
		Grid grid22 = (grid4 = grid21);
		context.PushParent(grid4);
		Grid grid23 = grid4;
		ColumnDefinitions columnDefinitions4 = new ColumnDefinitions();
		columnDefinitions4.Capacity = 2;
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(90.0, GridUnitType.Pixel)));
		columnDefinitions4.Add(new ColumnDefinition(new GridLength(1.0, GridUnitType.Star)));
		grid23.ColumnDefinitions = columnDefinitions4;
		RowDefinitions rowDefinitions3 = new RowDefinitions();
		rowDefinitions3.Capacity = 3;
		rowDefinitions3.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions3.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		rowDefinitions3.Add(new RowDefinition(new GridLength(0.0, GridUnitType.Auto)));
		grid23.RowDefinitions = rowDefinitions3;
		Controls children30 = grid23.Children;
		TextBlock textBlock27;
		TextBlock textBlock26 = (textBlock27 = new TextBlock());
		((ISupportInitialize)textBlock26).BeginInit();
		children30.Add(textBlock26);
		Grid.SetRow(textBlock27, 0);
		Grid.SetColumn(textBlock27, 0);
		textBlock27.Classes.Add("label");
		textBlock27.Text = "orientation";
		((ISupportInitialize)textBlock27).EndInit();
		Controls children31 = grid23.Children;
		TextBlock textBlock29;
		TextBlock textBlock28 = (textBlock29 = new TextBlock());
		((ISupportInitialize)textBlock28).BeginInit();
		children31.Add(textBlock28);
		TextBlock textBlock30 = (textBlock10 = textBlock29);
		context.PushParent(textBlock10);
		TextBlock textBlock31 = textBlock10;
		Grid.SetRow(textBlock31, 0);
		Grid.SetColumn(textBlock31, 1);
		textBlock31.Classes.Add("value");
		textBlock31.FontSize = 12.0;
		StyledProperty<string?> textProperty3 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension4 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EOrientationText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding4 = compiledBindingExtension4.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock31, textProperty3, binding4);
		context.PopParent();
		((ISupportInitialize)textBlock30).EndInit();
		Controls children32 = grid23.Children;
		TextBlock textBlock33;
		TextBlock textBlock32 = (textBlock33 = new TextBlock());
		((ISupportInitialize)textBlock32).BeginInit();
		children32.Add(textBlock32);
		Grid.SetRow(textBlock33, 1);
		Grid.SetColumn(textBlock33, 0);
		textBlock33.Classes.Add("label");
		textBlock33.Text = "local";
		((ISupportInitialize)textBlock33).EndInit();
		Controls children33 = grid23.Children;
		TextBlock textBlock35;
		TextBlock textBlock34 = (textBlock35 = new TextBlock());
		((ISupportInitialize)textBlock34).BeginInit();
		children33.Add(textBlock34);
		TextBlock textBlock36 = (textBlock10 = textBlock35);
		context.PushParent(textBlock10);
		TextBlock textBlock37 = textBlock10;
		Grid.SetRow(textBlock37, 1);
		Grid.SetColumn(textBlock37, 1);
		textBlock37.Classes.Add("value");
		textBlock37.FontSize = 12.0;
		StyledProperty<string?> textProperty4 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension5 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002ELocalText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding5 = compiledBindingExtension5.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock37, textProperty4, binding5);
		context.PopParent();
		((ISupportInitialize)textBlock36).EndInit();
		Controls children34 = grid23.Children;
		TextBlock textBlock39;
		TextBlock textBlock38 = (textBlock39 = new TextBlock());
		((ISupportInitialize)textBlock38).BeginInit();
		children34.Add(textBlock38);
		Grid.SetRow(textBlock39, 2);
		Grid.SetColumn(textBlock39, 0);
		textBlock39.Classes.Add("label");
		textBlock39.Text = "global";
		((ISupportInitialize)textBlock39).EndInit();
		Controls children35 = grid23.Children;
		TextBlock textBlock41;
		TextBlock textBlock40 = (textBlock41 = new TextBlock());
		((ISupportInitialize)textBlock40).BeginInit();
		children35.Add(textBlock40);
		TextBlock textBlock42 = (textBlock10 = textBlock41);
		context.PushParent(textBlock10);
		TextBlock textBlock43 = textBlock10;
		Grid.SetRow(textBlock43, 2);
		Grid.SetColumn(textBlock43, 1);
		textBlock43.Classes.Add("value");
		textBlock43.FontSize = 12.0;
		StyledProperty<string?> textProperty5 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension6 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EGlobalText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding6 = compiledBindingExtension6.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock43, textProperty5, binding6);
		context.PopParent();
		((ISupportInitialize)textBlock42).EndInit();
		context.PopParent();
		((ISupportInitialize)grid22).EndInit();
		Controls children36 = stackPanel15.Children;
		TextBlock textBlock45;
		TextBlock textBlock44 = (textBlock45 = new TextBlock());
		((ISupportInitialize)textBlock44).BeginInit();
		children36.Add(textBlock44);
		TextBlock textBlock46 = (textBlock10 = textBlock45);
		context.PushParent(textBlock10);
		TextBlock textBlock47 = textBlock10;
		textBlock47.Classes.Add("label");
		textBlock47.TextWrapping = TextWrapping.Wrap;
		textBlock47.FontFamily = new FontFamily(((IUriContext)context).BaseUri, "Consolas");
		textBlock47.MaxLines = 3;
		StyledProperty<string?> textProperty6 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension7 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002ECalibrationText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding7 = compiledBindingExtension7.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock47, textProperty6, binding7);
		context.PopParent();
		((ISupportInitialize)textBlock46).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel14).EndInit();
		context.PopParent();
		((ISupportInitialize)grid12).EndInit();
		context.PopParent();
		((ISupportInitialize)border3).EndInit();
		Controls children37 = grid9.Children;
		PageScroller pageScroller2;
		PageScroller pageScroller = (pageScroller2 = new PageScroller());
		((ISupportInitialize)pageScroller).BeginInit();
		children37.Add(pageScroller);
		PageScroller pageScroller4;
		PageScroller pageScroller3 = (pageScroller4 = pageScroller2);
		context.PushParent(pageScroller4);
		Grid.SetColumn(pageScroller4, 2);
		pageScroller4.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
		StackPanel stackPanel17;
		StackPanel stackPanel16 = (stackPanel17 = new StackPanel());
		((ISupportInitialize)stackPanel16).BeginInit();
		pageScroller4.Content = stackPanel16;
		StackPanel stackPanel18 = (stackPanel4 = stackPanel17);
		context.PushParent(stackPanel4);
		StackPanel stackPanel19 = stackPanel4;
		stackPanel19.Spacing = 10.0;
		Controls children38 = stackPanel19.Children;
		Border border9;
		Border border8 = (border9 = new Border());
		((ISupportInitialize)border8).BeginInit();
		children38.Add(border8);
		Border border10 = (border4 = border9);
		context.PushParent(border4);
		Border border11 = border4;
		border11.Classes.Add("card");
		StackPanel stackPanel21;
		StackPanel stackPanel20 = (stackPanel21 = new StackPanel());
		((ISupportInitialize)stackPanel20).BeginInit();
		border11.Child = stackPanel20;
		StackPanel stackPanel22 = (stackPanel4 = stackPanel21);
		context.PushParent(stackPanel4);
		StackPanel stackPanel23 = stackPanel4;
		stackPanel23.Spacing = 6.0;
		Controls children39 = stackPanel23.Children;
		TextBlock textBlock49;
		TextBlock textBlock48 = (textBlock49 = new TextBlock());
		((ISupportInitialize)textBlock48).BeginInit();
		children39.Add(textBlock48);
		textBlock49.Classes.Add("section");
		textBlock49.Text = "THE BOX";
		((ISupportInitialize)textBlock49).EndInit();
		Controls children40 = stackPanel23.Children;
		TextBlock textBlock51;
		TextBlock textBlock50 = (textBlock51 = new TextBlock());
		((ISupportInitialize)textBlock50).BeginInit();
		children40.Add(textBlock50);
		textBlock51.Classes.Add("label");
		textBlock51.TextWrapping = TextWrapping.Wrap;
		textBlock51.Text = "A negative X is measured from the right edge, which is what makes one setting work at any width.";
		((ISupportInitialize)textBlock51).EndInit();
		Controls children41 = stackPanel23.Children;
		TextBlock textBlock53;
		TextBlock textBlock52 = (textBlock53 = new TextBlock());
		((ISupportInitialize)textBlock52).BeginInit();
		children41.Add(textBlock52);
		TextBlock textBlock54 = (textBlock10 = textBlock53);
		context.PushParent(textBlock10);
		TextBlock textBlock55 = textBlock10;
		textBlock55.Classes.Add("label");
		textBlock55.Height = 30.0;
		textBlock55.TextWrapping = TextWrapping.Wrap;
		textBlock55.MaxLines = 2;
		textBlock55.TextTrimming = TextTrimming.CharacterEllipsis;
		StyledProperty<string?> textProperty7 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension8 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EScaleText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding8 = compiledBindingExtension8.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock55, textProperty7, binding8);
		CompiledBindingExtension compiledBindingExtension9 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EScaleText_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension10 = compiledBindingExtension9.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3((ToolTip)(object)textBlock55, compiledBindingExtension10);
		context.PopParent();
		((ISupportInitialize)textBlock54).EndInit();
		Controls children42 = stackPanel23.Children;
		TextBlock textBlock57;
		TextBlock textBlock56 = (textBlock57 = new TextBlock());
		((ISupportInitialize)textBlock56).BeginInit();
		children42.Add(textBlock56);
		textBlock57.Classes.Add("label");
		textBlock57.Text = "x";
		((ISupportInitialize)textBlock57).EndInit();
		Controls children43 = stackPanel23.Children;
		NumericUpDown numericUpDown2;
		NumericUpDown numericUpDown = (numericUpDown2 = new NumericUpDown());
		((ISupportInitialize)numericUpDown).BeginInit();
		children43.Add(numericUpDown);
		NumericUpDown numericUpDown4;
		NumericUpDown numericUpDown3 = (numericUpDown4 = numericUpDown2);
		context.PushParent(numericUpDown4);
		NumericUpDown numericUpDown5 = numericUpDown4;
		StyledProperty<decimal?> valueProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension compiledBindingExtension11 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EOffsetX_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension binding9 = compiledBindingExtension11.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(numericUpDown5, valueProperty, binding9);
		numericUpDown5.Minimum = decimal.Parse("-8000", CultureInfo.InvariantCulture);
		numericUpDown5.Maximum = decimal.Parse("8000", CultureInfo.InvariantCulture);
		numericUpDown5.Increment = decimal.Parse("1", CultureInfo.InvariantCulture);
		context.PopParent();
		((ISupportInitialize)numericUpDown3).EndInit();
		Controls children44 = stackPanel23.Children;
		TextBlock textBlock59;
		TextBlock textBlock58 = (textBlock59 = new TextBlock());
		((ISupportInitialize)textBlock58).BeginInit();
		children44.Add(textBlock58);
		textBlock59.Classes.Add("label");
		textBlock59.Text = "y";
		((ISupportInitialize)textBlock59).EndInit();
		Controls children45 = stackPanel23.Children;
		NumericUpDown numericUpDown7;
		NumericUpDown numericUpDown6 = (numericUpDown7 = new NumericUpDown());
		((ISupportInitialize)numericUpDown6).BeginInit();
		children45.Add(numericUpDown6);
		NumericUpDown numericUpDown8 = (numericUpDown4 = numericUpDown7);
		context.PushParent(numericUpDown4);
		NumericUpDown numericUpDown9 = numericUpDown4;
		StyledProperty<decimal?> valueProperty2 = NumericUpDown.ValueProperty;
		CompiledBindingExtension compiledBindingExtension12 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EOffsetY_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension binding10 = compiledBindingExtension12.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(numericUpDown9, valueProperty2, binding10);
		numericUpDown9.Minimum = decimal.Parse("0", CultureInfo.InvariantCulture);
		numericUpDown9.Maximum = decimal.Parse("8000", CultureInfo.InvariantCulture);
		numericUpDown9.Increment = decimal.Parse("1", CultureInfo.InvariantCulture);
		context.PopParent();
		((ISupportInitialize)numericUpDown8).EndInit();
		Controls children46 = stackPanel23.Children;
		TextBlock textBlock61;
		TextBlock textBlock60 = (textBlock61 = new TextBlock());
		((ISupportInitialize)textBlock60).BeginInit();
		children46.Add(textBlock60);
		textBlock61.Classes.Add("label");
		textBlock61.Text = "width";
		((ISupportInitialize)textBlock61).EndInit();
		Controls children47 = stackPanel23.Children;
		NumericUpDown numericUpDown11;
		NumericUpDown numericUpDown10 = (numericUpDown11 = new NumericUpDown());
		((ISupportInitialize)numericUpDown10).BeginInit();
		children47.Add(numericUpDown10);
		NumericUpDown numericUpDown12 = (numericUpDown4 = numericUpDown11);
		context.PushParent(numericUpDown4);
		NumericUpDown numericUpDown13 = numericUpDown4;
		StyledProperty<decimal?> valueProperty3 = NumericUpDown.ValueProperty;
		CompiledBindingExtension compiledBindingExtension13 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EWidth_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension binding11 = compiledBindingExtension13.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(numericUpDown13, valueProperty3, binding11);
		numericUpDown13.Minimum = decimal.Parse("1", CultureInfo.InvariantCulture);
		numericUpDown13.Maximum = decimal.Parse("4000", CultureInfo.InvariantCulture);
		numericUpDown13.Increment = decimal.Parse("1", CultureInfo.InvariantCulture);
		context.PopParent();
		((ISupportInitialize)numericUpDown12).EndInit();
		Controls children48 = stackPanel23.Children;
		TextBlock textBlock63;
		TextBlock textBlock62 = (textBlock63 = new TextBlock());
		((ISupportInitialize)textBlock62).BeginInit();
		children48.Add(textBlock62);
		textBlock63.Classes.Add("label");
		textBlock63.Text = "height";
		((ISupportInitialize)textBlock63).EndInit();
		Controls children49 = stackPanel23.Children;
		NumericUpDown numericUpDown15;
		NumericUpDown numericUpDown14 = (numericUpDown15 = new NumericUpDown());
		((ISupportInitialize)numericUpDown14).BeginInit();
		children49.Add(numericUpDown14);
		NumericUpDown numericUpDown16 = (numericUpDown4 = numericUpDown15);
		context.PushParent(numericUpDown4);
		NumericUpDown numericUpDown17 = numericUpDown4;
		StyledProperty<decimal?> valueProperty4 = NumericUpDown.ValueProperty;
		CompiledBindingExtension compiledBindingExtension14 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EHeight_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension binding12 = compiledBindingExtension14.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(numericUpDown17, valueProperty4, binding12);
		numericUpDown17.Minimum = decimal.Parse("1", CultureInfo.InvariantCulture);
		numericUpDown17.Maximum = decimal.Parse("1000", CultureInfo.InvariantCulture);
		numericUpDown17.Increment = decimal.Parse("1", CultureInfo.InvariantCulture);
		context.PopParent();
		((ISupportInitialize)numericUpDown16).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel22).EndInit();
		context.PopParent();
		((ISupportInitialize)border10).EndInit();
		Controls children50 = stackPanel19.Children;
		Border border13;
		Border border12 = (border13 = new Border());
		((ISupportInitialize)border12).BeginInit();
		children50.Add(border12);
		Border border14 = (border4 = border13);
		context.PushParent(border4);
		Border border15 = border4;
		border15.Classes.Add("card");
		StackPanel stackPanel25;
		StackPanel stackPanel24 = (stackPanel25 = new StackPanel());
		((ISupportInitialize)stackPanel24).BeginInit();
		border15.Child = stackPanel24;
		StackPanel stackPanel26 = (stackPanel4 = stackPanel25);
		context.PushParent(stackPanel4);
		StackPanel stackPanel27 = stackPanel4;
		stackPanel27.Spacing = 6.0;
		Controls children51 = stackPanel27.Children;
		TextBlock textBlock65;
		TextBlock textBlock64 = (textBlock65 = new TextBlock());
		((ISupportInitialize)textBlock64).BeginInit();
		children51.Add(textBlock64);
		textBlock65.Classes.Add("section");
		textBlock65.Text = "THE LINES";
		((ISupportInitialize)textBlock65).EndInit();
		Controls children52 = stackPanel27.Children;
		TextBlock textBlock67;
		TextBlock textBlock66 = (textBlock67 = new TextBlock());
		((ISupportInitialize)textBlock66).BeginInit();
		children52.Add(textBlock66);
		textBlock67.Classes.Add("label");
		textBlock67.TextWrapping = TextWrapping.Wrap;
		textBlock67.Text = "Top row of each line inside the box, and how many rows it covers.";
		((ISupportInitialize)textBlock67).EndInit();
		Controls children53 = stackPanel27.Children;
		TextBlock textBlock69;
		TextBlock textBlock68 = (textBlock69 = new TextBlock());
		((ISupportInitialize)textBlock68).BeginInit();
		children53.Add(textBlock68);
		textBlock69.Classes.Add("label");
		textBlock69.Text = "orientation y";
		((ISupportInitialize)textBlock69).EndInit();
		Controls children54 = stackPanel27.Children;
		NumericUpDown numericUpDown19;
		NumericUpDown numericUpDown18 = (numericUpDown19 = new NumericUpDown());
		((ISupportInitialize)numericUpDown18).BeginInit();
		children54.Add(numericUpDown18);
		NumericUpDown numericUpDown20 = (numericUpDown4 = numericUpDown19);
		context.PushParent(numericUpDown4);
		NumericUpDown numericUpDown21 = numericUpDown4;
		StyledProperty<decimal?> valueProperty5 = NumericUpDown.ValueProperty;
		CompiledBindingExtension compiledBindingExtension15 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EOrientationY_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension binding13 = compiledBindingExtension15.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(numericUpDown21, valueProperty5, binding13);
		numericUpDown21.Minimum = decimal.Parse("0", CultureInfo.InvariantCulture);
		numericUpDown21.Maximum = decimal.Parse("1000", CultureInfo.InvariantCulture);
		numericUpDown21.Increment = decimal.Parse("1", CultureInfo.InvariantCulture);
		context.PopParent();
		((ISupportInitialize)numericUpDown20).EndInit();
		Controls children55 = stackPanel27.Children;
		TextBlock textBlock71;
		TextBlock textBlock70 = (textBlock71 = new TextBlock());
		((ISupportInitialize)textBlock70).BeginInit();
		children55.Add(textBlock70);
		textBlock71.Classes.Add("label");
		textBlock71.Text = "local y";
		((ISupportInitialize)textBlock71).EndInit();
		Controls children56 = stackPanel27.Children;
		NumericUpDown numericUpDown23;
		NumericUpDown numericUpDown22 = (numericUpDown23 = new NumericUpDown());
		((ISupportInitialize)numericUpDown22).BeginInit();
		children56.Add(numericUpDown22);
		NumericUpDown numericUpDown24 = (numericUpDown4 = numericUpDown23);
		context.PushParent(numericUpDown4);
		NumericUpDown numericUpDown25 = numericUpDown4;
		StyledProperty<decimal?> valueProperty6 = NumericUpDown.ValueProperty;
		CompiledBindingExtension compiledBindingExtension16 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002ELocalY_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension binding14 = compiledBindingExtension16.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(numericUpDown25, valueProperty6, binding14);
		numericUpDown25.Minimum = decimal.Parse("0", CultureInfo.InvariantCulture);
		numericUpDown25.Maximum = decimal.Parse("1000", CultureInfo.InvariantCulture);
		numericUpDown25.Increment = decimal.Parse("1", CultureInfo.InvariantCulture);
		context.PopParent();
		((ISupportInitialize)numericUpDown24).EndInit();
		Controls children57 = stackPanel27.Children;
		TextBlock textBlock73;
		TextBlock textBlock72 = (textBlock73 = new TextBlock());
		((ISupportInitialize)textBlock72).BeginInit();
		children57.Add(textBlock72);
		textBlock73.Classes.Add("label");
		textBlock73.Text = "global y";
		((ISupportInitialize)textBlock73).EndInit();
		Controls children58 = stackPanel27.Children;
		NumericUpDown numericUpDown27;
		NumericUpDown numericUpDown26 = (numericUpDown27 = new NumericUpDown());
		((ISupportInitialize)numericUpDown26).BeginInit();
		children58.Add(numericUpDown26);
		NumericUpDown numericUpDown28 = (numericUpDown4 = numericUpDown27);
		context.PushParent(numericUpDown4);
		NumericUpDown numericUpDown29 = numericUpDown4;
		StyledProperty<decimal?> valueProperty7 = NumericUpDown.ValueProperty;
		CompiledBindingExtension compiledBindingExtension17 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EGlobalY_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension binding15 = compiledBindingExtension17.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(numericUpDown29, valueProperty7, binding15);
		numericUpDown29.Minimum = decimal.Parse("0", CultureInfo.InvariantCulture);
		numericUpDown29.Maximum = decimal.Parse("1000", CultureInfo.InvariantCulture);
		numericUpDown29.Increment = decimal.Parse("1", CultureInfo.InvariantCulture);
		context.PopParent();
		((ISupportInitialize)numericUpDown28).EndInit();
		Controls children59 = stackPanel27.Children;
		TextBlock textBlock75;
		TextBlock textBlock74 = (textBlock75 = new TextBlock());
		((ISupportInitialize)textBlock74).BeginInit();
		children59.Add(textBlock74);
		textBlock75.Classes.Add("label");
		textBlock75.Text = "line height";
		((ISupportInitialize)textBlock75).EndInit();
		Controls children60 = stackPanel27.Children;
		NumericUpDown numericUpDown31;
		NumericUpDown numericUpDown30 = (numericUpDown31 = new NumericUpDown());
		((ISupportInitialize)numericUpDown30).BeginInit();
		children60.Add(numericUpDown30);
		NumericUpDown numericUpDown32 = (numericUpDown4 = numericUpDown31);
		context.PushParent(numericUpDown4);
		NumericUpDown numericUpDown33 = numericUpDown4;
		StyledProperty<decimal?> valueProperty8 = NumericUpDown.ValueProperty;
		CompiledBindingExtension compiledBindingExtension18 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002ELineHeight_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = NumericUpDown.ValueProperty;
		CompiledBindingExtension binding16 = compiledBindingExtension18.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(numericUpDown33, valueProperty8, binding16);
		numericUpDown33.Minimum = decimal.Parse("1", CultureInfo.InvariantCulture);
		numericUpDown33.Maximum = decimal.Parse("200", CultureInfo.InvariantCulture);
		numericUpDown33.Increment = decimal.Parse("1", CultureInfo.InvariantCulture);
		context.PopParent();
		((ISupportInitialize)numericUpDown32).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel26).EndInit();
		context.PopParent();
		((ISupportInitialize)border14).EndInit();
		Controls children61 = stackPanel19.Children;
		Border border17;
		Border border16 = (border17 = new Border());
		((ISupportInitialize)border16).BeginInit();
		children61.Add(border16);
		Border border18 = (border4 = border17);
		context.PushParent(border4);
		Border border19 = border4;
		border19.Classes.Add("card");
		StyledProperty<bool> isVisibleProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension19 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EHasProblems_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding17 = compiledBindingExtension19.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(border19, isVisibleProperty, binding17);
		StackPanel stackPanel29;
		StackPanel stackPanel28 = (stackPanel29 = new StackPanel());
		((ISupportInitialize)stackPanel28).BeginInit();
		border19.Child = stackPanel28;
		StackPanel stackPanel30 = (stackPanel4 = stackPanel29);
		context.PushParent(stackPanel4);
		StackPanel stackPanel31 = stackPanel4;
		stackPanel31.Spacing = 4.0;
		Controls children62 = stackPanel31.Children;
		TextBlock textBlock77;
		TextBlock textBlock76 = (textBlock77 = new TextBlock());
		((ISupportInitialize)textBlock76).BeginInit();
		children62.Add(textBlock76);
		textBlock77.Classes.Add("section");
		textBlock77.Text = "PROBLEMS";
		textBlock77.Foreground = new ImmutableSolidColorBrush(4294937210u);
		((ISupportInitialize)textBlock77).EndInit();
		Controls children63 = stackPanel31.Children;
		TextBlock textBlock79;
		TextBlock textBlock78 = (textBlock79 = new TextBlock());
		((ISupportInitialize)textBlock78).BeginInit();
		children63.Add(textBlock78);
		TextBlock textBlock80 = (textBlock10 = textBlock79);
		context.PushParent(textBlock10);
		TextBlock textBlock81 = textBlock10;
		textBlock81.Classes.Add("bad");
		textBlock81.TextWrapping = TextWrapping.Wrap;
		StyledProperty<string?> textProperty8 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension20 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EProblems_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding18 = compiledBindingExtension20.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock81, textProperty8, binding18);
		context.PopParent();
		((ISupportInitialize)textBlock80).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel30).EndInit();
		context.PopParent();
		((ISupportInitialize)border18).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel18).EndInit();
		context.PopParent();
		((ISupportInitialize)pageScroller3).EndInit();
		context.PopParent();
		((ISupportInitialize)grid8).EndInit();
		Controls children64 = grid5.Children;
		StackPanel stackPanel33;
		StackPanel stackPanel32 = (stackPanel33 = new StackPanel());
		((ISupportInitialize)stackPanel32).BeginInit();
		children64.Add(stackPanel32);
		StackPanel stackPanel34 = (stackPanel4 = stackPanel33);
		context.PushParent(stackPanel4);
		StackPanel stackPanel35 = stackPanel4;
		Grid.SetRow(stackPanel35, 2);
		stackPanel35.Spacing = 8.0;
		stackPanel35.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		Controls children65 = stackPanel35.Children;
		Avalonia.Controls.Panel panel2;
		Avalonia.Controls.Panel panel = (panel2 = new Avalonia.Controls.Panel());
		((ISupportInitialize)panel).BeginInit();
		children65.Add(panel);
		Avalonia.Controls.Panel panel4;
		Avalonia.Controls.Panel panel3 = (panel4 = panel2);
		context.PushParent(panel4);
		panel4.Height = 34.0;
		Controls children66 = panel4.Children;
		TextBlock textBlock83;
		TextBlock textBlock82 = (textBlock83 = new TextBlock());
		((ISupportInitialize)textBlock82).BeginInit();
		children66.Add(textBlock82);
		TextBlock textBlock84 = (textBlock10 = textBlock83);
		context.PushParent(textBlock10);
		TextBlock textBlock85 = textBlock10;
		textBlock85.Classes.Add("ok");
		textBlock85.TextWrapping = TextWrapping.Wrap;
		textBlock85.MaxLines = 2;
		textBlock85.TextTrimming = TextTrimming.CharacterEllipsis;
		StyledProperty<string?> textProperty9 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension21 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding19 = compiledBindingExtension21.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock85, textProperty9, binding19);
		CompiledBindingExtension compiledBindingExtension22 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension23 = compiledBindingExtension22.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3((ToolTip)(object)textBlock85, compiledBindingExtension23);
		StyledProperty<bool> isVisibleProperty2 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension24 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Not().Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EStatusIsBad_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding20 = compiledBindingExtension24.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock85, isVisibleProperty2, binding20);
		context.PopParent();
		((ISupportInitialize)textBlock84).EndInit();
		Controls children67 = panel4.Children;
		TextBlock textBlock87;
		TextBlock textBlock86 = (textBlock87 = new TextBlock());
		((ISupportInitialize)textBlock86).BeginInit();
		children67.Add(textBlock86);
		TextBlock textBlock88 = (textBlock10 = textBlock87);
		context.PushParent(textBlock10);
		TextBlock textBlock89 = textBlock10;
		textBlock89.Classes.Add("bad");
		textBlock89.TextWrapping = TextWrapping.Wrap;
		textBlock89.MaxLines = 2;
		textBlock89.TextTrimming = TextTrimming.CharacterEllipsis;
		StyledProperty<string?> textProperty10 = TextBlock.TextProperty;
		CompiledBindingExtension compiledBindingExtension25 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = TextBlock.TextProperty;
		CompiledBindingExtension binding21 = compiledBindingExtension25.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock89, textProperty10, binding21);
		CompiledBindingExtension compiledBindingExtension26 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EStatus_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = ToolTip.TipProperty;
		CompiledBindingExtension compiledBindingExtension27 = compiledBindingExtension26.ProvideValue(context);
		context.ProvideTargetProperty = null;
		XamlDynamicSetters._003C_003EXamlDynamicSetter_3((ToolTip)(object)textBlock89, compiledBindingExtension27);
		StyledProperty<bool> isVisibleProperty3 = Visual.IsVisibleProperty;
		CompiledBindingExtension compiledBindingExtension28 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EStatusIsBad_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Visual.IsVisibleProperty;
		CompiledBindingExtension binding22 = compiledBindingExtension28.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(textBlock89, isVisibleProperty3, binding22);
		context.PopParent();
		((ISupportInitialize)textBlock88).EndInit();
		context.PopParent();
		((ISupportInitialize)panel3).EndInit();
		Controls children68 = stackPanel35.Children;
		StackPanel stackPanel37;
		StackPanel stackPanel36 = (stackPanel37 = new StackPanel());
		((ISupportInitialize)stackPanel36).BeginInit();
		children68.Add(stackPanel36);
		StackPanel stackPanel38 = (stackPanel4 = stackPanel37);
		context.PushParent(stackPanel4);
		StackPanel stackPanel39 = stackPanel4;
		stackPanel39.Orientation = Orientation.Horizontal;
		stackPanel39.Spacing = 8.0;
		Controls children69 = stackPanel39.Children;
		Button button23;
		Button button22 = (button23 = new Button());
		((ISupportInitialize)button22).BeginInit();
		children69.Add(button22);
		button23.Name = "FindButton";
		element = button23;
		context.AvaloniaNameScope.Register("FindButton", element);
		button23.Content = "Find the HUD";
		((ISupportInitialize)button23).EndInit();
		Controls children70 = stackPanel39.Children;
		Button button25;
		Button button24 = (button25 = new Button());
		((ISupportInitialize)button24).BeginInit();
		children70.Add(button24);
		button25.Name = "GrabButton";
		element = button25;
		context.AvaloniaNameScope.Register("GrabButton", element);
		button25.Content = "Grab a frame";
		((ISupportInitialize)button25).EndInit();
		Controls children71 = stackPanel39.Children;
		Button button27;
		Button button26 = (button27 = new Button());
		((ISupportInitialize)button26).BeginInit();
		children71.Add(button26);
		Button button28 = (button4 = button27);
		context.PushParent(button4);
		Button button29 = button4;
		button29.Content = "Apply";
		StyledProperty<ICommand?> commandProperty2 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension29 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EApplyCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding23 = compiledBindingExtension29.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button29, commandProperty2, binding23);
		context.PopParent();
		((ISupportInitialize)button28).EndInit();
		Controls children72 = stackPanel39.Children;
		Button button31;
		Button button30 = (button31 = new Button());
		((ISupportInitialize)button30).BeginInit();
		children72.Add(button30);
		Button button32 = (button4 = button31);
		context.PushParent(button4);
		Button button33 = button4;
		button33.Content = "Reload saved";
		StyledProperty<ICommand?> commandProperty3 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension30 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002EReloadCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding24 = compiledBindingExtension30.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button33, commandProperty3, binding24);
		context.PopParent();
		((ISupportInitialize)button32).EndInit();
		Controls children73 = stackPanel39.Children;
		Button button35;
		Button button34 = (button35 = new Button());
		((ISupportInitialize)button34).BeginInit();
		children73.Add(button34);
		Button button36 = (button4 = button35);
		context.PushParent(button4);
		Button button37 = button4;
		button37.Content = "Defaults";
		StyledProperty<ICommand?> commandProperty4 = Button.CommandProperty;
		CompiledBindingExtension compiledBindingExtension31 = new CompiledBindingExtension(new CompiledBindingPathBuilder(1).Property(XamlIlHelpers.Uplink_002EPanel_002EViewModels_002ECaptureAreaViewModel_002CUplink_002EPanel_002ERestoreDefaultsCommand_0021Property(), PropertyInfoAccessorFactory.CreateInpcPropertyAccessor).Build());
		context.ProvideTargetProperty = Button.CommandProperty;
		CompiledBindingExtension binding25 = compiledBindingExtension31.ProvideValue(context);
		context.ProvideTargetProperty = null;
		AvaloniaObjectExtensions.Bind(button37, commandProperty4, binding25);
		context.PopParent();
		((ISupportInitialize)button36).EndInit();
		Controls children74 = stackPanel39.Children;
		Button button39;
		Button button38 = (button39 = new Button());
		((ISupportInitialize)button38).BeginInit();
		children74.Add(button38);
		button39.Name = "CloseButton";
		element = button39;
		context.AvaloniaNameScope.Register("CloseButton", element);
		button39.Content = "Close";
		((ISupportInitialize)button39).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel38).EndInit();
		context.PopParent();
		((ISupportInitialize)stackPanel34).EndInit();
		context.PopParent();
		((ISupportInitialize)grid3).EndInit();
		context.PopParent();
		((ISupportInitialize)P_1).EndInit();
		if (P_1 is StyledElement styled)
		{
			NameScope.SetNameScope(styled, context.AvaloniaNameScope);
		}
		context.AvaloniaNameScope.Complete();
	}

	[CompilerGenerated]
	private static void _0021XamlIlPopulateTrampoline(CaptureAreaWindow P_0)
	{
		if (_0021XamlIlPopulateOverride != null)
		{
			_0021XamlIlPopulateOverride(P_0);
		}
		else
		{
			_0021XamlIlPopulate(XamlIlRuntimeHelpers.CreateRootServiceProviderV3(null), P_0);
		}
	}
}
