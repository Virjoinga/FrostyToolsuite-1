using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "SelectVec4EntityData")]
	public class SelectVec4Entity : SelectPropertyEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectVec4";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get
			{
				List<ConnectionDesc> outProperties = new List<ConnectionDesc>();
				outProperties.AddRange(base.Properties);
				outProperties.Add(new ConnectionDesc("Out", Direction.Out));
				return outProperties;
			}
		}

		public SelectVec4Entity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
