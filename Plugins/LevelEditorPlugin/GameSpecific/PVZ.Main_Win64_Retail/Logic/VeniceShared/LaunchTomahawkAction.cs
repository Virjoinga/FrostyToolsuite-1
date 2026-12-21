using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LaunchTomahawkActionData")]
	public class LaunchTomahawkAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "LaunchTomahawkAction";

		public LaunchTomahawkAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

