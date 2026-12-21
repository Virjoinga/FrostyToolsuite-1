using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "NUICommanderEntityData")]
	public class NUICommanderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "NUICommander";

		public NUICommanderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

