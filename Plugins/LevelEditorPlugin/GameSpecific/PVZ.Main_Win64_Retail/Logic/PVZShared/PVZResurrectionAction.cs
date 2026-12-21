using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZResurrectionActionData")]
	public class PVZResurrectionAction : PVZCommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZResurrectionAction";

		public PVZResurrectionAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

