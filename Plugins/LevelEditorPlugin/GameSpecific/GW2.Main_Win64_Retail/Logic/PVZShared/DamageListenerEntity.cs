using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DamageListenerEntityData")]
	public class DamageListenerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DamageListener";

		public DamageListenerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

