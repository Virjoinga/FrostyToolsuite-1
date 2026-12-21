using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "CompareIntRangeEntityData")]
	public class CompareIntRangeEntity : CompareEntityBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareIntRange";
		public override dynamic Realm => Data.Realm;
        public override IEnumerable<ConnectionDesc> Events
        {
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In),
				new ConnectionDesc("InRange", Direction.Out)
			};
		}
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Value", Direction.In)
			};
		}

		public CompareIntRangeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
