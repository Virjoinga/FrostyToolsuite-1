using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RadarScanActionData")]
	public class RadarScanAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "RadarScanAction";

		public RadarScanAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

