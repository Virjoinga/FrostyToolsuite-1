using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FadeEntityData")]
	public class FadeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Fade";

		public FadeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

