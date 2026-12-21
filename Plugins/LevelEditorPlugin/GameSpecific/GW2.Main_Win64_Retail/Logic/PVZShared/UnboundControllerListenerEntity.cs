using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UnboundControllerListenerEntityData")]
	public class UnboundControllerListenerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UnboundControllerListener";

		public UnboundControllerListenerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

