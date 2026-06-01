using Godot;
using System;

public partial class Main : Node2D
{
	public Scene scene;
	public int width;
	public int height;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Vector2 windowSize = GetViewport().GetVisibleRect().Size;
		width = (int)windowSize.X;
		height = (int)windowSize.Y;
		scene = new Scene(2000, 7, width, height);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		scene.Update();
		QueueRedraw();
	}

	public override void _Draw()
	{
		for (int i = 0; i < scene.cells.Length; i++)
		{
			DrawCircle(new Vector2((float)scene.cells[i].x, (float)scene.cells[i].y), 5, scene.typecol[scene.cells[i].Type]);
		}
	}


	public class Scene
	{
		public Cell[] cells;
		public Color[] typecol;
		public float[,] minradius;
		public float[,] maxradius;
		public float[,] attraction;
		int width;
		int height;

		public Scene(int cellnb, int typenb, int width, int height)
		{
			this.width = width;
			this.height = height;
			Random rand = new Random();
			minradius = new float[typenb, typenb];
			maxradius = new float[typenb, typenb];
			attraction = new float[typenb, typenb];
			for (int i = 0; i < typenb; i++)
			{
				for (int j = 0; j < typenb; j++)
				{
					minradius[i, j] = 10.0f + (float)rand.NextDouble() * 40.0f;
					maxradius[i, j] = minradius[i, j] + 50.0f + (float)rand.NextDouble() * 40.0f;
					attraction[i, j] = (-0.1f + (float)rand.NextDouble() * 0.2f) * 2.0f;
				}
			}
			cells = new Cell[cellnb];
			typecol = new Color[typenb];
			rand = new Random();
			for (int i = 0; i < cellnb; i++)
			{
				cells[i] = new Cell(rand.Next(0, width), rand.Next(0, height), rand.Next(0, typenb));
			}
			for (int i = 0; i < typenb; i++)
			{
				typecol[i] = new Color((float)rand.NextDouble(), (float)rand.NextDouble(), (float)rand.NextDouble(), 0.6f);
			}
		}
		public void Update()
		{
			for (int i = 0; i < cells.Length; i++)
			{
				cells[i].Update(this.cells, this.minradius, this.maxradius, this.attraction);
				if (cells[i].x < 0) cells[i].x = 0;
				else if (cells[i].x > width) cells[i].x = width;
				if (cells[i].y < 0) cells[i].y = 0;
				else if (cells[i].y > height) cells[i].y = height;
			}
		}
	}

	public class Cell
	{
		public double x;
		public double y;
		public double Velx;
		public double Vely;
		public int Type;
		//public float attraction = 0.05f;
		public float repulsion = 0.5f;
		public float damping = 0.8f;

		public Cell(int x, int y, int Type)
		{
			this.x = x;
			this.y = y;
			this.Velx = 0;
			this.Vely = 0;
			this.Type = Type;
		}
		public void Update(Cell[] cells, float[,] minradius, float[,] maxradius, float[,] attraction)
		{
			this.Velx *= damping;
			this.Vely *= damping;

			for (int i = 0; i < cells.Length; i++)
			{
				if (cells[i] == this) continue;

				double dx = cells[i].x - this.x;
				double dy = cells[i].y - this.y;
				double dist = Math.Sqrt(dx * dx + dy * dy);
				if (dist == 0) continue;

				int otherType = cells[i].Type;
				double force;
				if (dist < minradius[this.Type, otherType])
				{
					// Repulsion: scales with overlap depth — pushes away
					force = -repulsion * (minradius[this.Type, otherType] - dist) / minradius[this.Type, otherType];
				}
				else if (dist < maxradius[this.Type, otherType])
				{
					// Spring attraction: scales with how far past minradius — pulls toward
					double t = (dist - minradius[this.Type, otherType]) / (maxradius[this.Type, otherType] - minradius[this.Type, otherType]);
					force = attraction[this.Type, otherType] * t;
				}
				else continue;

				// dx/dist is unit vector toward neighbor; force sign handles direction
				this.Velx += (dx / dist) * force;
				this.Vely += (dy / dist) * force;
			}

			this.x += this.Velx;
			this.y += this.Vely;
		}
	}
}
