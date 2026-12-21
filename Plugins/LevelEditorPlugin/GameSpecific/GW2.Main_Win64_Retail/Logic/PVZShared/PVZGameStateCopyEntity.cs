using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZGameStateCopyEntityData")]
	public class PVZGameStateCopyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZGameStateCopy";

		public PVZGameStateCopyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

