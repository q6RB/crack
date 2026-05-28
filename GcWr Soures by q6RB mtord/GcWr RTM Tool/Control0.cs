using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// Token: 0x02000007 RID: 7
internal class Control0 : Control
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000070 RID: 112 RVA: 0x00008E24 File Offset: 0x00007024
	// (set) Token: 0x06000071 RID: 113 RVA: 0x000041EE File Offset: 0x000023EE
	public Color Color_0
	{
		get
		{
			return this.color_0;
		}
		set
		{
			this.color_0 = value;
			Control0.smethod_0(this);
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000072 RID: 114 RVA: 0x000041FD File Offset: 0x000023FD
	// (set) Token: 0x06000073 RID: 115 RVA: 0x00004205 File Offset: 0x00002405
	public bool Boolean_0
	{
		get
		{
			return this.bool_0;
		}
		set
		{
			this.bool_0 = value;
			Control0.smethod_0(this);
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000074 RID: 116 RVA: 0x00004214 File Offset: 0x00002414
	// (set) Token: 0x06000075 RID: 117 RVA: 0x0000421C File Offset: 0x0000241C
	public bool Boolean_1
	{
		get
		{
			return this.bool_1;
		}
		set
		{
			this.bool_1 = value;
			Control0.smethod_0(this);
		}
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00008E3C File Offset: 0x0000703C
	public Control0()
	{
		base.Size = new Size(this.int_0, this.int_1);
		base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
	}

	// Token: 0x06000077 RID: 119 RVA: 0x0000422B File Offset: 0x0000242B
	protected virtual void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
	{
		base.SetBoundsCore(x, y, this.int_0, this.int_1, specified);
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00008E8C File Offset: 0x0000708C
	protected virtual void OnPaint(PaintEventArgs e)
	{
		using (Bitmap bitmap = Control0.smethod_1(this.int_0, this.int_1))
		{
			using (Graphics graphics = Control0.smethod_2(bitmap))
			{
				Control0.smethod_4(Control0.smethod_3(e), InterpolationMode.HighQualityBicubic);
				Control0.smethod_5(graphics, SmoothingMode.HighQuality);
				Control0.smethod_6(graphics, PixelOffsetMode.HighQuality);
				Control0.smethod_7(graphics, Color.Transparent);
				Brush brush = Control0.smethod_8(this.Boolean_1 ? (this.Boolean_0 ? Color.LimeGreen : Color.Red) : this.Color_0);
				graphics.FillRectangle(brush, new Rectangle(0, 3, 3, 17));
				e.Graphics.DrawImageUnscaled(bitmap, 0, 0);
			}
		}
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00004243 File Offset: 0x00002443
	static void smethod_0(Control control_0)
	{
		control_0.Invalidate();
	}

	// Token: 0x0600007A RID: 122 RVA: 0x0000424B File Offset: 0x0000244B
	static Bitmap smethod_1(int int_2, int int_3)
	{
		return new Bitmap(int_2, int_3);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00004254 File Offset: 0x00002454
	static Graphics smethod_2(Image image_0)
	{
		return Graphics.FromImage(image_0);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x0000425C File Offset: 0x0000245C
	static Graphics smethod_3(PaintEventArgs paintEventArgs_0)
	{
		return paintEventArgs_0.Graphics;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00004264 File Offset: 0x00002464
	static void smethod_4(Graphics graphics_0, InterpolationMode interpolationMode_0)
	{
		graphics_0.InterpolationMode = interpolationMode_0;
	}

	// Token: 0x0600007E RID: 126 RVA: 0x0000426D File Offset: 0x0000246D
	static void smethod_5(Graphics graphics_0, SmoothingMode smoothingMode_0)
	{
		graphics_0.SmoothingMode = smoothingMode_0;
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00004276 File Offset: 0x00002476
	static void smethod_6(Graphics graphics_0, PixelOffsetMode pixelOffsetMode_0)
	{
		graphics_0.PixelOffsetMode = pixelOffsetMode_0;
	}

	// Token: 0x06000080 RID: 128 RVA: 0x0000427F File Offset: 0x0000247F
	static void smethod_7(Graphics graphics_0, Color color_1)
	{
		graphics_0.Clear(color_1);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00004288 File Offset: 0x00002488
	static SolidBrush smethod_8(Color color_1)
	{
		return new SolidBrush(color_1);
	}

	// Token: 0x04000007 RID: 7
	private int int_0 = 3;

	// Token: 0x04000008 RID: 8
	private int int_1 = 23;

	// Token: 0x04000009 RID: 9
	private Color color_0 = Color.LimeGreen;

	// Token: 0x0400000A RID: 10
	private bool bool_0;

	// Token: 0x0400000B RID: 11
	private bool bool_1;
}
