using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AnimatedDriverEntityData")]
	public class AnimatedDriverEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimatedDriver";

		public AnimatedDriverEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

