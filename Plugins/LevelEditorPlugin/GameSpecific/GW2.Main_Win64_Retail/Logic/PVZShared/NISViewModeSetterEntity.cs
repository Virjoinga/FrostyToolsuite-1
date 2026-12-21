using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "NISViewModeSetterEntityData")]
	public class NISViewModeSetterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "NISViewModeSetter";

		public NISViewModeSetterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

