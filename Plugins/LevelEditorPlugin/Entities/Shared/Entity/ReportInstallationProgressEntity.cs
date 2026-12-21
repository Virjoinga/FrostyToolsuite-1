using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "ReportInstallationProgressEntityData")]
	public class ReportInstallationProgressEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ReportInstallationProgress";
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Installing", Direction.Out)
			};
		}

		public ReportInstallationProgressEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
