using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "KillAllEntityData")]
	public class KillAllEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "KillAll";

		public KillAllEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

