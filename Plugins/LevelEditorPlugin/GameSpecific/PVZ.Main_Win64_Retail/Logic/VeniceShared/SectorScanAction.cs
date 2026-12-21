using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SectorScanActionData")]
	public class SectorScanAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "SectorScanAction";

		public SectorScanAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

