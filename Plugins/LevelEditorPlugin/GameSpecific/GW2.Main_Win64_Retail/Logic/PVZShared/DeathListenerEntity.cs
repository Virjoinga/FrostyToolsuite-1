using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DeathListenerEntityData")]
	public class DeathListenerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DeathListener";

		public DeathListenerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

