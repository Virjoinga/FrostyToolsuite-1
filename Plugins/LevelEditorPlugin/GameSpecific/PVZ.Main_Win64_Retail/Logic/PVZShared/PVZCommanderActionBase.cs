using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZCommanderActionBaseData")]
	public class PVZCommanderActionBase : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCommanderActionBase";

		public PVZCommanderActionBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

