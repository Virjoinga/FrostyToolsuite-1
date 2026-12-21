using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZCaptureActionData")]
	public class PVZCaptureAction : PVZCommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCaptureAction";

		public PVZCaptureAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

