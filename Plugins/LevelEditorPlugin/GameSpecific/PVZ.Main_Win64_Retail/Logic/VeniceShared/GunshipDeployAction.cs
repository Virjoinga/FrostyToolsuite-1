using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "GunshipDeployActionData")]
	public class GunshipDeployAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "GunshipDeployAction";

		public GunshipDeployAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

