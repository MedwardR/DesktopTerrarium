using System.Numerics;
using Ambient.Backend.Contracts;
using Ambient.Backend.Features;
using Ambient.Backend.Kernel;
using Ambient.Backend.Mathematics;
using Ambient.Frontend.WindowsHybrid.Graphics;
using Ambient.Frontend.WindowsHybrid.Input;

namespace DesktopTerrarium;

internal class Plant : Node, ITransformable
{
	public float MoveSpeed { get; set; }
	public LinearTransform Transform { get; }
	public RasterGraphic Graphics { get; }

	protected bool _isMirrored;

	public Plant()
	{
		MoveSpeed = 100f;
		Transform = new();
		Graphics = new(Transform);

		_isMirrored = false;
	}

	public override void Update(float deltaTime)
	{
		var position = Transform.Position;
		var cursor = ScreenInformation.GetMousePosition();

		if (position != cursor)
		{
			var difference = cursor - position;

			var direction = Vector2.Normalize(difference);
			var movement = direction * MoveSpeed * deltaTime;

			if (difference.Length() >= movement.Length())
			{
				Transform.Position += movement;
			}
			else Transform.Position = cursor;

			bool shouldBeMirrored = cursor.X < position.X;

			if (_isMirrored != shouldBeMirrored)
			{
				Transform.Flip(Axis.X);
			}
			_isMirrored = shouldBeMirrored;

			var angle = Angle.FromVector(shouldBeMirrored ? -difference : difference);
			Transform.Rotation = angle;
		}
	}
}
