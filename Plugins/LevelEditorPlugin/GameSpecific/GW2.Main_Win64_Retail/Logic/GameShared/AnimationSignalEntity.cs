using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AnimationSignalEntityData")]
	public class AnimationSignalEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimationSignal";

		public AnimationSignalEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

